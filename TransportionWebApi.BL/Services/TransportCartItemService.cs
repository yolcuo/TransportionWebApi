using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Threading.Tasks;
using TransportionWebApi.BL.Interfaces;
using TransportionWebApi.Core.Constants;
using TransportionWebApi.Core.Exceptions;
using TransportionWebApi.Core.Interfaces;
using TransportionWebApi.Core.Interfaces.Repositories;
using TransportionWebApi.Core.Models.Pagination;
using TransportionWebApi.Entities.DTOs.TransportCartItem;
using TransportionWebApi.Entities.Entities;
using TransportionWebApi.Entities.Enums;

namespace TransportionWebApi.BL.Services;

public class TransportCartItemService : ITransportCartItemService
{
    private readonly IGenericRepository<TransportCartItem> _transportCartItem;
    private readonly IGenericRepository<Transport> _transport;
    private readonly IGenericRepository<Product> _product;
    private readonly IGenericRepository<Service> _service;
    private readonly IUnitOfWork _unitOfWork;
    public TransportCartItemService(IGenericRepository<TransportCartItem> transportCartItem, IGenericRepository<Transport> transport, IGenericRepository<Product> product, IGenericRepository<Service> service, IUnitOfWork unitOfWork)
    {
        _transportCartItem = transportCartItem;
        _transport = transport;
        _product = product;
        _service = service;
        _unitOfWork = unitOfWork;
    }
    public async Task<TransportCartItemDto?> GetByIdAsync(Guid id)
    {
        var x = await _transportCartItem.GetByIdAsync(id);
        return x == null ? null : Map(x);
    }
    public async Task<List<TransportCartItemDto>> GetAllAsync(Guid transportId)
    {
        await GetTransport(transportId, false);
        return (await _transportCartItem.GetAllAsync(x => x.TransportId == transportId)).OrderBy(x => x.CreatedDate).Select(Map).ToList();
    }
    private async Task<Transport> GetTransport(Guid id, bool edit = true)
    {
        if (id == Guid.Empty) throw new ValidationException(ApiMessageKeys.FieldRequired, ApiFieldKeys.TransportId);
        var t = await _transport.GetByIdAsync(id) ?? throw new NotFoundException(ApiMessageKeys.EntityNotFound, ApiEntityKeys.Transport);
        if (edit && (t.Status == TransportStatus.Completed || t.Status == TransportStatus.Cancelled))
            throw new ConflictException(ApiMessageKeys.TransportClosed);
        return t;
    }
    private static decimal Number(decimal value, int scale = 2)
    {
        if (value < 0 || value > (scale == 6 ? 999999999999.999999m : 9999999999999999.99m))
            throw new ValidationException(ApiMessageKeys.NumericValueOutOfRange);
        return decimal.Round(value, scale, MidpointRounding.AwayFromZero);
    }
    private static TransportCartItemDto Map(TransportCartItem x) => new()
    {
        Id = x.Id,
        CreatedDate = x.CreatedDate,
        CreatedBy = x.CreatedBy,
        UpdatedDate = x.UpdatedDate,
        UpdatedBy = x.UpdatedBy,
        TransportId = x.TransportId,
        ItemType = x.ItemType,
        ProductId = x.ProductId,
        ServiceId = x.ServiceId,
        TransactionType = x.TransactionType,
        Name = x.Name,
        Quantity = x.Quantity,
        UnitPrice = x.UnitPrice,
        TotalAmount = x.TotalAmount,
        Description = x.Description,
        RentalStartDate = x.RentalStartDate,
        RentalEndDate = x.RentalEndDate,
        ItemNote = x.ItemNote,
        RentalPriceType = x.RentalPriceType,
        ServicePricingType = x.ServicePricingType
    };
    private static string? Text(string? value, int max)
    {
        value = string.IsNullOrWhiteSpace(value) ? null : value.Trim();
        if (value?.Length > max) throw new ValidationException(ApiMessageKeys.TextTooLong);
        return value;
    }
    private async Task SetCatalog(TransportCartItem x, string? name, decimal? price)
    {
        switch (x.ItemType)
        {
            case CartItemType.Product:
                if (!x.ProductId.HasValue || x.ServiceId.HasValue || name != null || price.HasValue) throw new ValidationException(ApiMessageKeys.InvalidProductLine);
                var p = await _product.GetByIdAsync(x.ProductId.Value) ?? throw new NotFoundException(ApiMessageKeys.EntityNotFound, ApiEntityKeys.Product);
                x.Name = p.Name;
                if (x.TransactionType == TransactionType.Sale && p.CanBeSold && p.SalePrice.HasValue) x.UnitPrice = Number(p.SalePrice.Value);
                else if (x.TransactionType == TransactionType.Rental && p.CanBeRented && p.RentalPrice.HasValue && p.RentalPriceType.HasValue && Enum.IsDefined(p.RentalPriceType.Value))
                { x.UnitPrice = Number(p.RentalPrice.Value); x.RentalPriceType = p.RentalPriceType; }
                else throw new ValidationException(ApiMessageKeys.ProductTransactionNotSupported);
                break;
            case CartItemType.Service:
                if (!x.ServiceId.HasValue || x.ProductId.HasValue || x.TransactionType != TransactionType.Service || name != null || price.HasValue) throw new ValidationException(ApiMessageKeys.InvalidServiceLine);
                var s = await _service.GetByIdAsync(x.ServiceId.Value) ?? throw new NotFoundException(ApiMessageKeys.EntityNotFound, ApiEntityKeys.Service);
                if (!Enum.IsDefined(s.PricingType)) throw new ValidationException(ApiMessageKeys.InvalidFieldValue, ApiFieldKeys.PricingType);
                x.Name = s.Name; x.UnitPrice = Number(s.UnitPrice); x.ServicePricingType = s.PricingType;
                break;
            case CartItemType.AdditionalFee:
                if (x.ProductId.HasValue || x.ServiceId.HasValue || x.TransactionType.HasValue || !price.HasValue) throw new ValidationException(ApiMessageKeys.InvalidAdditionalFee);
                x.Name = Text(name, 200) ?? throw new ValidationException(ApiMessageKeys.FieldRequired, ApiFieldKeys.FeeName);
                x.UnitPrice = Number(price.Value);
                break;
            default: throw new ValidationException(ApiMessageKeys.TransportLinesManagedByCalculation);
        }
    }
    private static void Apply(TransportCartItem x, decimal quantity, string? description, DateTime? start, DateTime? end, string? note)
    {
        x.Quantity = Number(quantity, 6);
        if (x.Quantity <= 0) throw new ValidationException(ApiMessageKeys.FieldPositive, ApiFieldKeys.Quantity);
        if (x.ItemType == CartItemType.Product && decimal.Truncate(x.Quantity) != x.Quantity) throw new ValidationException(ApiMessageKeys.ProductQuantityInteger);
        if (x.ServicePricingType == ServicePricingType.Fixed && x.Quantity != 1) throw new ValidationException(ApiMessageKeys.FixedServiceQuantityOne);
        decimal multiplier = 1;
        if (x.TransactionType == TransactionType.Rental)
        {
            if (!start.HasValue || !end.HasValue || end.Value <= start.Value) throw new ValidationException(ApiMessageKeys.ValidRentalDatesRequired);
            if (x.RentalPriceType == RentalPriceType.Daily) multiplier = (decimal)Math.Ceiling((end.Value - start.Value).TotalDays);
        }
        else if (start.HasValue || end.HasValue) throw new ValidationException(ApiMessageKeys.RentalDatesOnlyForRentals);
        x.RentalStartDate = start; x.RentalEndDate = end;
        x.Description = Text(description, 1000); x.ItemNote = Text(note, 1000);
        try { x.TotalAmount = Number(x.Quantity * x.UnitPrice * multiplier); }
        catch (OverflowException) { throw new ValidationException(ApiMessageKeys.CartCalculationOverflow); }
    }
    public async Task<TransportCartItemDto> AddAsync(CreateTransportCartItemDto request)
    {
        await GetTransport(request.TransportId);
        var x = new TransportCartItem { TransportId = request.TransportId, ItemType = request.ItemType, ProductId = request.ProductId, ServiceId = request.ServiceId, TransactionType = request.TransactionType };
        await SetCatalog(x, request.Name, request.UnitPrice);
        Apply(x, request.Quantity, request.Description, request.RentalStartDate, request.RentalEndDate, request.ItemNote);
        await _transportCartItem.AddAsync(x);
        await _unitOfWork.SaveChangesAsync();
        return Map(x);
    }
    public async Task<TransportCartItemDto?> UpdateAsync(Guid id, UpdateTransportCartItemDto request)
    {
        var x = await _transportCartItem.GetByIdAsync(id);
        if (x == null) return null;
        await GetTransport(x.TransportId);
        if (x.ItemType == CartItemType.Transport) throw new ConflictException(ApiMessageKeys.TransportLinesManagedByCalculation);
        if (x.ItemType == CartItemType.AdditionalFee)
        {
            if (request.Name != null) x.Name = Text(request.Name, 200) ?? throw new ValidationException(ApiMessageKeys.FieldRequired, ApiFieldKeys.FeeName);
            if (request.UnitPrice.HasValue) x.UnitPrice = Number(request.UnitPrice.Value);
        }
        else if (request.Name != null || request.UnitPrice.HasValue) throw new ValidationException(ApiMessageKeys.CatalogPriceNameImmutable);
        Apply(x, request.Quantity, request.Description, request.RentalStartDate, request.RentalEndDate, request.ItemNote);
        _transportCartItem.Update(x);
        await _unitOfWork.SaveChangesAsync();
        return Map(x);
    }
    public async Task<bool> DeleteAsync(Guid id)
    {
        var x = await _transportCartItem.GetByIdAsync(id);
        if (x == null) return false;
        await GetTransport(x.TransportId);
        if (x.ItemType == CartItemType.Transport) throw new ConflictException(ApiMessageKeys.TransportLinesManagedByCalculation);
        _transportCartItem.Delete(x);
        await _unitOfWork.SaveChangesAsync();
        return true;
    }
    public async Task<PagedResult<TransportCartItemDto>> GetPagedAsync(
    TransportCartItemListRequest request,
    CancellationToken cancellationToken = default)
    {
        await GetTransport(request.TransportId, false);

        var search = request.Search?.Trim();
        var sortBy = request.SortBy?.Trim().ToLowerInvariant();

        IOrderedQueryable<TransportCartItem> Sort<TKey>(
            IQueryable<TransportCartItem> query,
            Expression<Func<TransportCartItem, TKey>> key)
            => request.SortDescending
                ? query.OrderByDescending(key)
                : query.OrderBy(key);

        var result = await _transportCartItem.GetPagedAsync(
            request,
            query => sortBy switch
            {
                "name" => Sort(query, x => x.Name),
                "itemtype" => Sort(query, x => x.ItemType),
                "quantity" => Sort(query, x => x.Quantity),
                "unitprice" => Sort(query, x => x.UnitPrice),
                "totalamount" => Sort(query, x => x.TotalAmount),
                null or "" or "createddate" => Sort(query, x => x.CreatedDate),

                _ => throw new ValidationException(ApiMessageKeys.InvalidFieldValue, ApiFieldKeys.SortBy)
            },
            x => x.TransportId == request.TransportId
                && (!request.ItemType.HasValue ||
                    x.ItemType == request.ItemType.Value)
                && (!request.ProductId.HasValue ||
                    x.ProductId == request.ProductId.Value)
                && (!request.ServiceId.HasValue ||
                    x.ServiceId == request.ServiceId.Value)
                && (!request.TransactionType.HasValue ||
                    x.TransactionType == request.TransactionType.Value)
                && (string.IsNullOrEmpty(search) ||
                    x.Name.Contains(search) ||
                    (x.Description != null &&
                     x.Description.Contains(search)) ||
                    (x.ItemNote != null &&
                     x.ItemNote.Contains(search))),
            cancellationToken);

        return result.WithItems(
            result.Items.Select(Map).ToList());
    }
}
