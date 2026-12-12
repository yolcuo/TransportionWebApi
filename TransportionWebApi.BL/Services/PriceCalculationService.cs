using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Threading.Tasks;
using TransportionWebApi.BL.Interfaces;
using TransportionWebApi.Core.Exceptions;
using TransportionWebApi.Core.Interfaces;
using TransportionWebApi.Core.Interfaces.Repositories;
using TransportionWebApi.Core.Models.Pagination;
using TransportionWebApi.Entities.DTOs.PriceCalculation;
using TransportionWebApi.Entities.Entities;
using TransportionWebApi.Entities.Enums;
namespace TransportionWebApi.BL.Services;

using System.Data;
using TransportionWebApi.BL.Helpers;
using TransportionWebApi.Core.Constants;

public class PriceCalculationService : IPriceCalculationService
{
    private readonly IGenericRepository<PriceCalculation> repo;
    private readonly IGenericRepository<Transport> transports;
    private readonly IGenericRepository<TransportAssignment> assignments;
    private readonly IGenericRepository<CompanyAddress> companies;
    private readonly IGenericRepository<TransportAddress> addresses;
    private readonly IGenericRepository<PricingParameter> tariffs;
    private readonly IGenericRepository<AddressPricingParameter> addressTariffs;
    private readonly IGenericRepository<TransportItem> items;
    private readonly IGenericRepository<TransportCartItem> cart;
    private readonly IUnitOfWork uow;
    public PriceCalculationService(
        IGenericRepository<PriceCalculation> repo,
        IGenericRepository<Transport> transports,
        IGenericRepository<TransportAssignment> assignments,
        IGenericRepository<CompanyAddress> companies,
        IGenericRepository<TransportAddress> addresses,
        IGenericRepository<PricingParameter> tariffs,
        IGenericRepository<AddressPricingParameter> addressTariffs,
        IGenericRepository<TransportItem> items,
        IGenericRepository<TransportCartItem> cart,
        IUnitOfWork uow)
    {
        this.repo = repo;
        this.transports = transports;
        this.assignments = assignments;
        this.companies = companies;
        this.addresses = addresses;
        this.tariffs = tariffs;
        this.addressTariffs = addressTariffs;
        this.items = items;
        this.cart = cart;
        this.uow = uow;
    }
    private static PriceCalculationDto Map(PriceCalculation x) => new() { Id = x.Id, CreatedDate = x.CreatedDate, CreatedBy = x.CreatedBy, UpdatedDate = x.UpdatedDate, UpdatedBy = x.UpdatedBy, TransportId = x.TransportId, CompanyId = x.CompanyId, CompanyAddressId = x.CompanyAddressId, PricingParameterId = x.PricingParameterId, CompanyPickupDistanceKm = x.CompanyPickupDistanceKm, PickupDeliveryDistanceKm = x.PickupDeliveryDistanceKm, TotalDistanceKm = x.TotalDistanceKm, BaseAmount = x.BaseAmount, PricePerKm = x.PricePerKm, DistanceAmount = x.DistanceAmount, PickupAddressAmount = x.PickupAddressAmount, DeliveryAddressAmount = x.DeliveryAddressAmount, TransportItemsAmount = x.TransportItemsAmount, AssemblyAmount = x.AssemblyAmount, DisassemblyAmount = x.DisassemblyAmount, ProductsAmount = x.ProductsAmount, ServicesAmount = x.ServicesAmount, AdditionalFeesAmount = x.AdditionalFeesAmount, TotalAmount = x.TotalAmount, CalculationVersion = x.CalculationVersion, IsCurrent = x.IsCurrent, AddressPricingParameterId = x.AddressPricingParameterId };
    public async Task<PriceCalculationDto?> GetByIdAsync(Guid id) { var x = await repo.GetByIdAsync(id); return x == null ? null : Map(x); }
    public async Task<List<PriceCalculationDto>> GetAllAsync(Guid transportId) => (await repo.GetAllAsync(x => x.TransportId == transportId)).OrderByDescending(x => x.CreatedDate).Select(Map).ToList();

    public async Task<PriceCalculationDto?> GetCurrentAsync(Guid transportId) { var x = await repo.GetAsync(x => x.TransportId == transportId && x.IsCurrent); return x == null ? null : Map(x); }
    private static decimal Money(decimal x) => Math.Round(x, 2, MidpointRounding.AwayFromZero);
    private static decimal AddressAmount(TransportAddress a, AddressPricingParameter p)
    {
        if (!a.FloorNumber.HasValue || !a.HasElevator.HasValue || (a.HasElevator == true && !a.IsElevatorSuitable.HasValue) || !a.WalkingDistance.HasValue || !a.HasParkingArea.HasValue || !a.RequiresParkingPermit.HasValue || !a.RequiresExternalLift.HasValue || !a.RequiresStreetClosure.HasValue || (a.RequiresStreetClosure == true && !a.StreetClosurePermitBy.HasValue)) throw new ValidationException(ApiMessageKeys.CompleteAddressPricing);
        return Money((a.HasElevator == false || a.IsElevatorSuitable == false ? Math.Abs((decimal)a.FloorNumber.Value) * p.FloorPricePerFloor : 0) + a.WalkingDistance.Value * p.WalkingPricePerMeter + (a.HasParkingArea == false ? p.NoParkingAreaFee : 0) + (a.RequiresParkingPermit == true ? p.ParkingPermitFee : 0) + (a.RequiresExternalLift == true ? p.ExternalLiftFee : 0) + (a.RequiresStreetClosure == true ? p.StreetClosureFee : 0) + (a.RequiresStreetClosure == true && a.StreetClosurePermitBy == PermitResponsible.Company ? p.StreetClosurePermitFee : 0));
    }

    public async Task<PriceCalculationDto> CalculateAsync(
        CalculatePriceDto request)
    {
        await uow.BeginTransactionAsync(
            IsolationLevel.Serializable);

        try
        {
            var t = await transports.GetByIdAsync(request.TransportId)
                ?? throw new NotFoundException(ApiMessageKeys.EntityNotFound, ApiEntityKeys.Transport);
            if (t.Status is TransportStatus.Completed or TransportStatus.Cancelled) throw new ConflictException(ApiMessageKeys.TransportClosed);
            var a = await assignments.GetAsync(x => x.TransportId == t.Id && x.IsCurrent) ?? throw new ConflictException(ApiMessageKeys.CurrentAssignmentRequired);
            var company = await companies.GetByIdAsync(a.CompanyAddressId) ?? throw new NotFoundException(ApiMessageKeys.EntityNotFound, ApiEntityKeys.CompanyAddress);
            var pickup = await addresses.GetAsync(x => x.TransportId == t.Id && x.AddressRole == AddressRole.Pickup) ?? throw new ConflictException(ApiMessageKeys.PickupAddressRequired);
            var delivery = await addresses.GetAsync(x => x.TransportId == t.Id && x.AddressRole == AddressRole.Delivery) ?? throw new ConflictException(ApiMessageKeys.DeliveryAddressRequired);
            var date = t.TargetPickupDate ?? throw new ValidationException(ApiMessageKeys.FieldRequired, ApiFieldKeys.TargetPickupDate);
            var ps = await tariffs.GetAllAsync(x => x.IsActive && x.TransportType == t.TransportType && x.TransportScope == t.TransportScope && x.ValidFrom <= date && (!x.ValidUntil.HasValue || date < x.ValidUntil.Value));
            var aps = await addressTariffs.GetAllAsync(x => x.IsActive && x.ValidFrom <= date && (!x.ValidUntil.HasValue || date < x.ValidUntil.Value));
            if (ps.Count != 1 || aps.Count != 1) throw new ConflictException(ApiMessageKeys.ExactlyOneTariffRequired);
            var p = ps[0]; var ap = aps[0];
            if (!t.CompanyPickupDistanceKm.HasValue)
            {
                throw new ValidationException(
                    ApiMessageKeys.CompanyPickupDistanceRequired);
            }

            if (!t.PickupDeliveryDistanceKm.HasValue)
            {
                throw new ValidationException(
                    ApiMessageKeys.PickupDeliveryDistanceRequired);
            }

            var k1 = t.CompanyPickupDistanceKm.Value;

            var k2 = t.PickupDeliveryDistanceKm.Value;

            if (k1 < 0 || k2 < 0 ||
                k1 > 999999 || k2 > 999999)
            {
                throw new ValidationException(
                    ApiMessageKeys.InvalidTransportDistances);
            }

            var lines = await items.GetAllAsync(x => x.TransportId == t.Id); var basket = await cart.GetAllAsync(x => x.TransportId == t.Id); var history = await repo.GetAllAsync(x => x.TransportId == t.Id);
            var x = new PriceCalculation { TransportId = t.Id, CompanyId = a.CompanyId, CompanyAddressId = a.CompanyAddressId, PricingParameterId = p.Id, AddressPricingParameterId = ap.Id, CompanyPickupDistanceKm = k1, PickupDeliveryDistanceKm = k2, TotalDistanceKm = k1 + k2, BaseAmount = p.BaseAmount, PricePerKm = p.PricePerKm, DistanceAmount = Money((k1 + k2) * p.PricePerKm), PickupAddressAmount = AddressAmount(pickup, ap), DeliveryAddressAmount = AddressAmount(delivery, ap), TransportItemsAmount = lines.Sum(i => i.CalculatedAmount), AssemblyAmount = lines.Sum(i => i.AssemblyAmount), DisassemblyAmount = lines.Sum(i => i.DisassemblyAmount), ProductsAmount = basket.Where(i => i.ItemType == CartItemType.Product).Sum(i => i.TotalAmount), ServicesAmount = basket.Where(i => i.ItemType == CartItemType.Service).Sum(i => i.TotalAmount), AdditionalFeesAmount = basket.Where(i => i.ItemType == CartItemType.AdditionalFee).Sum(i => i.TotalAmount), CalculationVersion = history.Select(i => i.CalculationVersion).DefaultIfEmpty(0).Max() + 1, IsCurrent = true };
            var main = Money(x.BaseAmount + x.DistanceAmount + x.PickupAddressAmount + x.DeliveryAddressAmount + x.TransportItemsAmount + x.AssemblyAmount + x.DisassemblyAmount);
            x.TotalAmount = Money(main + x.ProductsAmount + x.ServicesAmount + x.AdditionalFeesAmount);
            x.InputSnapshotHash = PriceCalculationHashHelper.Generate(
    t,
    a,
    company,
    pickup,
    delivery,
    lines,
    basket);
            foreach (var old in history.Where(i => i.IsCurrent)) { old.IsCurrent = false; repo.Update(old); }
            await uow.SaveChangesAsync();
            var mainLines = basket.Where(i => i.ItemType == CartItemType.Transport).ToList(); if (mainLines.Count > 1) throw new ConflictException(ApiMessageKeys.DuplicateTransportCartLines);
            var line = mainLines.SingleOrDefault(); if (line == null) { line = new TransportCartItem { TransportId = t.Id, ItemType = CartItemType.Transport, Name = "Transport", Quantity = 1, UnitPrice = main, TotalAmount = main }; await cart.AddAsync(line); } else { line.Quantity = 1; line.UnitPrice = main; line.TotalAmount = main; cart.Update(line); }
            await repo.AddAsync(x); t.CalculatedAmount = x.TotalAmount; transports.Update(t); await uow.SaveChangesAsync(); await uow.CommitTransactionAsync(); return Map(x);
        }
        catch { await uow.RollbackTransactionAsync(); throw; }
    }
    public async Task<PagedResult<PriceCalculationDto>> GetPagedAsync(
    PriceCalculationListRequest request,
    CancellationToken cancellationToken = default)
    {
        if (request.TransportId == Guid.Empty)
            throw new ValidationException(ApiMessageKeys.FieldRequired, ApiFieldKeys.TransportId);

        if (await transports.GetByIdAsync(request.TransportId) == null)
            throw new NotFoundException(ApiMessageKeys.EntityNotFound, ApiEntityKeys.Transport);

        if (!string.IsNullOrWhiteSpace(request.Search))
            throw new ValidationException(ApiMessageKeys.SearchNotSupported);

        if (request.CalculationVersion is <= 0)
            throw new ValidationException(ApiMessageKeys.InvalidFieldValue, ApiFieldKeys.CalculationVersion);

        var sortBy = request.SortBy?.Trim().ToLowerInvariant();

        IOrderedQueryable<PriceCalculation> Sort<TKey>(
            IQueryable<PriceCalculation> query,
            Expression<Func<PriceCalculation, TKey>> key)
            => request.SortDescending
                ? query.OrderByDescending(key)
                : query.OrderBy(key);

        var result = await repo.GetPagedAsync(
            request,
            query => sortBy switch
            {
                "calculationversion" => Sort(query, x => x.CalculationVersion),
                "totalamount" => Sort(query, x => x.TotalAmount),
                "totaldistancekm" => Sort(query, x => x.TotalDistanceKm),
                "baseamount" => Sort(query, x => x.BaseAmount),
                "priceperkm" => Sort(query, x => x.PricePerKm),
                "iscurrent" => Sort(query, x => x.IsCurrent),
                null or "" or "createddate" => Sort(query, x => x.CreatedDate),

                _ => throw new ValidationException(ApiMessageKeys.InvalidFieldValue, ApiFieldKeys.SortBy)
            },
            x => x.TransportId == request.TransportId
                && (!request.CompanyId.HasValue ||
                    x.CompanyId == request.CompanyId.Value)
                && (!request.IsCurrent.HasValue ||
                    x.IsCurrent == request.IsCurrent.Value)
                && (!request.CalculationVersion.HasValue ||
                    x.CalculationVersion == request.CalculationVersion.Value),
            cancellationToken);

        return result.WithItems(
            result.Items.Select(Map).ToList());
    }

}
