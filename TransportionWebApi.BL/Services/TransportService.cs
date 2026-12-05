using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using TransportionWebApi.BL.Interfaces;
using TransportionWebApi.Core.Constants;
using TransportionWebApi.Core.Exceptions;
using TransportionWebApi.Core.Interfaces;
using TransportionWebApi.Core.Interfaces.Repositories;
using TransportionWebApi.Entities.DTOs.Transport;
using TransportionWebApi.Entities.Entities;
using TransportionWebApi.Entities.Enums;
namespace TransportionWebApi.BL.Services;

using TransportionWebApi.Core.Interfaces;
public class TransportService : ITransportService
{
private readonly IGenericRepository<Transport> repo;
private readonly IGenericRepository<Customer> customers;
private readonly IGenericRepository<Personnel> personnels;
private readonly IGenericRepository<Company> companies;
private readonly IGenericRepository<CompanyAddress> companyAddresses;
private readonly IGenericRepository<TransportAssignment> assignments;
private readonly IGenericRepository<TransportAddress> addresses;
private readonly IGenericRepository<TransportItem> items;
private readonly IGenericRepository<TransportCartItem> cart;
private readonly IGenericRepository<PriceCalculation> calculations;
private readonly IGenericRepository<TransportOfferHistory> offers;
private readonly IUnitOfWork uow;
    private readonly ICurrentUserService _currentUserService;
    public TransportService(IGenericRepository<Transport> repo, IGenericRepository<Customer> customers, IGenericRepository<Personnel> personnels, IGenericRepository<Company> companies, IGenericRepository<CompanyAddress> companyAddresses, IGenericRepository<TransportAssignment> assignments, IGenericRepository<TransportAddress> addresses, IGenericRepository<TransportItem> items, IGenericRepository<TransportCartItem> cart, IGenericRepository<PriceCalculation> calculations, IGenericRepository<TransportOfferHistory> offers, IUnitOfWork uow, ICurrentUserService currentUserService)
    {
        this.repo = repo; this.customers = customers; this.personnels = personnels; this.companies = companies; this.companyAddresses = companyAddresses; this.assignments = assignments; this.addresses = addresses; this.items = items; this.cart = cart; this.calculations = calculations; this.offers = offers; this.uow = uow;
        _currentUserService = currentUserService;
    }
    private static TransportDto Map(Transport x) => new() { Id = x.Id, CreatedDate = x.CreatedDate, CreatedBy = x.CreatedBy, UpdatedDate = x.UpdatedDate, UpdatedBy = x.UpdatedBy, CustomerId = x.CustomerId, TransportNumber = x.TransportNumber, TransportType = x.TransportType, TransportScope = x.TransportScope, Status = x.Status, Description = x.Description, InternalNote = x.InternalNote, SourceChannel = x.SourceChannel, EstimatedTotalVolume = x.EstimatedTotalVolume, EstimatedTotalWeight = x.EstimatedTotalWeight, AssignedUserId = x.AssignedUserId, TargetPickupDate = x.TargetPickupDate, TargetDeliveryDate = x.TargetDeliveryDate, ActualPickupDate = x.ActualPickupDate, ActualDeliveryDate = x.ActualDeliveryDate, CalculatedAmount = x.CalculatedAmount, OfferedAmount = x.OfferedAmount,
    CompanyPickupDistanceKm = x.CompanyPickupDistanceKm,
    PickupDeliveryDistanceKm = x.PickupDeliveryDistanceKm,
    CancelledReason = x.CancelledReason, CancelledReasonDetail = x.CancelledReasonDetail };

private async Task<TransportDto> MapAsync(Transport x) {
 var dto=Map(x);var c=await customers.GetByIdAsync(x.CustomerId); if(c!=null)dto.CustomerDisplayName=c.CustomerType==CustomerType.Corporate?c.CompanyName??string.Empty:$"{c.FirstName} {c.LastName}".Trim();
 if(x.AssignedUserId.HasValue){var p=await personnels.GetByIdAsync(x.AssignedUserId.Value);if(p!=null)dto.AssignedUserName=$"{p.FirstName} {p.LastName}".Trim();}return dto;
}
public async Task<TransportDto?> GetByIdAsync(Guid id){var x=await repo.GetByIdAsync(id);return x==null?null:await MapAsync(x);}
public async Task<List<TransportDto>> GetAllAsync(Guid? customerId=null,TransportStatus? status=null,string? search=null){
 if(status.HasValue&&!Enum.IsDefined(status.Value))throw new ValidationException("Invalid status.");search=string.IsNullOrWhiteSpace(search)?null:search.Trim();
 var rows=await repo.GetAllAsync(x=>(!customerId.HasValue||x.CustomerId==customerId.Value)&&(!status.HasValue||x.Status==status.Value)&&(search==null||x.TransportNumber.Contains(search)||(x.Description!=null&&x.Description.Contains(search))));var result=new List<TransportDto>();foreach(var x in rows.OrderByDescending(x=>x.CreatedDate))result.Add(await MapAsync(x));return result;
}
private static void Open(Transport x){if(x.Status is TransportStatus.Completed or TransportStatus.Cancelled)throw new ConflictException("Transport is closed.");}
private async Task Validate(TransportType type,TransportScope scope,Guid? user,DateTime? pickup,DateTime? delivery,string? description,string? note){
 if(!Enum.IsDefined(type)||!Enum.IsDefined(scope))throw new ValidationException("Invalid transport type or scope.");if(pickup.HasValue&&delivery.HasValue&&delivery.Value<pickup.Value)throw new ValidationException("Delivery cannot precede pickup.");if(description?.Length>2000||note?.Length>2000)throw new ValidationException("Text exceeds maximum length.");if(user.HasValue&&await personnels.GetByIdAsync(user.Value)==null)throw new NotFoundException("Personnel not found.");
}
public async Task<TransportDto> AddAsync(CreateTransportDto request){
 await Validate(request.TransportType,request.TransportScope,request.AssignedUserId,request.TargetPickupDate,request.TargetDeliveryDate,request.Description,request.InternalNote);
 if(!Enum.IsDefined(request.SourceChannel))throw new ValidationException("Invalid source channel.");if(await customers.GetByIdAsync(request.CustomerId)==null)throw new NotFoundException("Customer not found.");if(await companies.GetByIdAsync(request.CompanyId)==null)throw new NotFoundException("Company not found.");var a=await companyAddresses.GetByIdAsync(request.CompanyAddressId)??throw new NotFoundException("Company address not found.");if(a.CompanyId!=request.CompanyId)throw new ValidationException("Company address mismatch.");
 var x=new Transport{Id=Guid.NewGuid(),TransportNumber="TR-"+Guid.NewGuid().ToString("N").ToUpperInvariant(),CustomerId=request.CustomerId,TransportType=request.TransportType,TransportScope=request.TransportScope,Description=request.Description?.Trim(),InternalNote=request.InternalNote?.Trim(),SourceChannel=request.SourceChannel,AssignedUserId=request.AssignedUserId,TargetPickupDate=request.TargetPickupDate,TargetDeliveryDate=request.TargetDeliveryDate,Status=TransportStatus.New};
 await repo.AddAsync(x);await assignments.AddAsync(new TransportAssignment{TransportId=x.Id,CompanyId=request.CompanyId,CompanyAddressId=request.CompanyAddressId,Status=TransportAssignmentStatus.Assigned,IsCurrent=true});await uow.SaveChangesAsync();return await MapAsync(x);
}
public async Task<TransportDto?> UpdateAsync(Guid id,UpdateTransportDto request){var x=await repo.GetByIdAsync(id);if(x==null)return null;Open(x);await Validate(request.TransportType,request.TransportScope,request.AssignedUserId,request.TargetPickupDate,request.TargetDeliveryDate,request.Description,request.InternalNote);x.TransportType=request.TransportType;x.TransportScope=request.TransportScope;x.AssignedUserId=request.AssignedUserId;x.TargetPickupDate=request.TargetPickupDate;x.TargetDeliveryDate=request.TargetDeliveryDate;x.Description=request.Description?.Trim();x.InternalNote=request.InternalNote?.Trim();repo.Update(x);await uow.SaveChangesAsync();return await MapAsync(x);}
public async Task<TransportDto?> UpdateStatusAsync(Guid id,UpdateTransportStatusDto request){
        var requiredPermission =
    request.Status == TransportStatus.Cancelled
        ? PermissionCodes.TransportCancel
        : PermissionCodes.TransportManageStatus;

        if (!await _currentUserService
            .HasPermissionAsync(requiredPermission))
        {
            throw new ForbiddenException(
                "You do not have permission to change the transport status.");
        }
        var x=await repo.GetByIdAsync(id);if(x==null)return null;if(!Enum.IsDefined(request.Status))throw new ValidationException("Invalid status.");if(x.Status==request.Status)return await MapAsync(x);Open(x);
 var allowed=request.Status==TransportStatus.Cancelled||(x.Status,request.Status) is (TransportStatus.New,TransportStatus.Sent) or (TransportStatus.Sent,TransportStatus.Approved) or (TransportStatus.Approved,TransportStatus.InProgress) or (TransportStatus.InProgress,TransportStatus.Completed);if(!allowed)throw new ConflictException("Invalid transport status transition.");
 if(request.Status==TransportStatus.Cancelled){if(!request.CancelledReason.HasValue||!Enum.IsDefined(request.CancelledReason.Value))throw new ValidationException("Cancellation reason required.");if(request.CancelledReasonDetail?.Length>1000)throw new ValidationException("Cancellation detail too long.");x.CancelledReason=request.CancelledReason;x.CancelledReasonDetail=request.CancelledReasonDetail?.Trim();}else if(request.CancelledReason.HasValue||!string.IsNullOrWhiteSpace(request.CancelledReasonDetail))throw new ValidationException("Cancellation details only allowed for cancellation.");
 x.Status=request.Status;repo.Update(x);await uow.SaveChangesAsync();return await MapAsync(x);}
public async Task<TransportDto?> UpdateActualDatesAsync(Guid id,UpdateTransportActualDatesDto request){var x=await repo.GetByIdAsync(id);if(x==null)return null;Open(x);if(request.ActualDeliveryDate.HasValue&&(!request.ActualPickupDate.HasValue||request.ActualDeliveryDate.Value<request.ActualPickupDate.Value))throw new ValidationException("Invalid actual dates.");if(request.ActualPickupDate>DateTime.UtcNow||request.ActualDeliveryDate>DateTime.UtcNow)throw new ValidationException("Actual dates cannot be in the future.");x.ActualPickupDate=request.ActualPickupDate;x.ActualDeliveryDate=request.ActualDeliveryDate;repo.Update(x);await uow.SaveChangesAsync();return await MapAsync(x);}
public async Task<bool> DeleteAsync(Guid id){var x=await repo.GetByIdAsync(id);if(x==null)return false;if(x.Status!=TransportStatus.New)throw new ConflictException("Only new transports can be deleted.");if(await calculations.AnyAsync(i=>i.TransportId==id)||await offers.AnyAsync(i=>i.TransportId==id))throw new ConflictException("Pricing history exists.");if(await addresses.AnyAsync(i=>i.TransportId==id)||await items.AnyAsync(i=>i.TransportId==id)||await cart.AnyAsync(i=>i.TransportId==id))throw new ConflictException("Remove transport details first.");var rows=await assignments.GetAllAsync(i=>i.TransportId==id);if(rows.Count>1||rows.Any(i=>i.Status!=TransportAssignmentStatus.Assigned))throw new ConflictException("Assignment history exists.");foreach(var a in rows)assignments.Delete(a);repo.Delete(x);await uow.SaveChangesAsync();return true;}

    public async Task<TransportDto?> UpdateDistancesAsync(
    Guid id,
    UpdateTransportDistanceDto request)
    {
        var x = await repo.GetByIdAsync(id);

        if (x == null)
            return null;

        Open(x);

        if (!request.CompanyPickupDistanceKm.HasValue ||
            !request.PickupDeliveryDistanceKm.HasValue)
        {
            throw new ValidationException(
                "Both distances must be provided.");
        }

        if (request.CompanyPickupDistanceKm.Value < 0 ||
            request.PickupDeliveryDistanceKm.Value < 0 ||
            request.CompanyPickupDistanceKm.Value > 999999 ||
            request.PickupDeliveryDistanceKm.Value > 999999)
        {
            throw new ValidationException(
                "Distances must be between 0 and 999999 km.");
        }

        x.CompanyPickupDistanceKm = Math.Round(
            request.CompanyPickupDistanceKm.Value,
            4,
            MidpointRounding.AwayFromZero);

        x.PickupDeliveryDistanceKm = Math.Round(
            request.PickupDeliveryDistanceKm.Value,
            4,
            MidpointRounding.AwayFromZero);

        repo.Update(x);

        await uow.SaveChangesAsync();

        return await MapAsync(x);
    }

}
