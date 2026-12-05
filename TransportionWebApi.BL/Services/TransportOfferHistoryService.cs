using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using TransportionWebApi.BL.Interfaces;
using TransportionWebApi.Core.Constants;
using TransportionWebApi.Core.Exceptions;
using TransportionWebApi.Core.Interfaces;
using TransportionWebApi.Core.Interfaces.Repositories;
using TransportionWebApi.Entities.DTOs.TransportOfferHistory;
using TransportionWebApi.Entities.Entities;
using TransportionWebApi.Entities.Enums;
namespace TransportionWebApi.BL.Services;

using TransportionWebApi.Core.Interfaces;
public class TransportOfferHistoryService : ITransportOfferHistoryService
{
private readonly IGenericRepository<TransportOfferHistory> repo;
private readonly IGenericRepository<Transport> transports;
private readonly IGenericRepository<PriceCalculation> calculations;
private readonly IUnitOfWork uow;
private readonly ICurrentUserService _currentUserService;
    public TransportOfferHistoryService(IGenericRepository<TransportOfferHistory> repo, IGenericRepository<Transport> transports, IGenericRepository<PriceCalculation> calculations, IUnitOfWork uow, ICurrentUserService currentUserService)
    {
        this.repo = repo; this.transports = transports; this.calculations = calculations; this.uow = uow;
        _currentUserService = currentUserService;
    }
    private static TransportOfferHistoryDto Map(TransportOfferHistory x) => new() { Id = x.Id, CreatedDate = x.CreatedDate, CreatedBy = x.CreatedBy, UpdatedDate = x.UpdatedDate, UpdatedBy = x.UpdatedBy, TransportId = x.TransportId, CalculatedAmount = x.CalculatedAmount, OfferedAmount = x.OfferedAmount, PreviousOfferedAmount = x.PreviousOfferedAmount, ChangeReason = x.ChangeReason, ChangeReasonDetail = x.ChangeReasonDetail, OfferStatus = x.OfferStatus, PriceCalculationId = x.PriceCalculationId };
public async Task<TransportOfferHistoryDto?> GetByIdAsync(Guid id) { var x = await repo.GetByIdAsync(id); return x == null ? null : Map(x); }
public async Task<List<TransportOfferHistoryDto>> GetAllAsync(Guid transportId) => (await repo.GetAllAsync(x => x.TransportId == transportId)).OrderByDescending(x=>x.CreatedDate).Select(Map).ToList();

public async Task<TransportOfferHistoryDto> AddAsync(CreateTransportOfferHistoryDto request)
{
 var t = await transports.GetByIdAsync(request.TransportId) ?? throw new NotFoundException("Transport not found.");
 if(t.Status is TransportStatus.Completed or TransportStatus.Cancelled) throw new ConflictException("Transport is closed.");
 if(request.OfferedAmount < 0 || request.OfferedAmount > 999999999999.99m || (request.ChangeReason.HasValue && !Enum.IsDefined(request.ChangeReason.Value))) throw new ValidationException("Invalid offer.");
 var c = await calculations.GetAsync(x=>x.TransportId==t.Id && x.IsCurrent) ?? throw new ConflictException("Calculate price first.");
 var x = new TransportOfferHistory { TransportId=t.Id, PriceCalculationId=c.Id, CalculatedAmount=c.TotalAmount, OfferedAmount=Math.Round(request.OfferedAmount,2,MidpointRounding.AwayFromZero), PreviousOfferedAmount=t.OfferedAmount, ChangeReason=request.ChangeReason, ChangeReasonDetail=request.ChangeReasonDetail?.Trim(), OfferStatus=OfferStatus.Draft };
 await repo.AddAsync(x); t.OfferedAmount=x.OfferedAmount; transports.Update(t); await uow.SaveChangesAsync(); return Map(x);
}
public async Task<TransportOfferHistoryDto?> UpdateStatusAsync(Guid id, UpdateOfferStatusDto request)
{
        var requiredPermission = request.OfferStatus switch
        {
            OfferStatus.Sent =>
                PermissionCodes.TransportOfferSend,

            OfferStatus.Approved =>
                PermissionCodes.TransportOfferApprove,

            OfferStatus.Rejected =>
                PermissionCodes.TransportOfferReject,

            _ => throw new ValidationException(
                "Invalid offer status.")
        };

        if (!await _currentUserService
            .HasPermissionAsync(requiredPermission))
        {
            throw new ForbiddenException(
                "You do not have permission to change the offer status.");
        }
        var x=await repo.GetByIdAsync(id); if(x==null)return null;
 if(x.OfferStatus==request.OfferStatus)return Map(x);
 var t=await transports.GetByIdAsync(x.TransportId) ?? throw new NotFoundException("Transport not found.");
 if(t.Status is TransportStatus.Completed or TransportStatus.Cancelled)throw new ConflictException("Transport is closed.");
 if(!((x.OfferStatus==OfferStatus.Draft && request.OfferStatus==OfferStatus.Sent)||(x.OfferStatus==OfferStatus.Sent && request.OfferStatus is OfferStatus.Approved or OfferStatus.Rejected)))throw new ConflictException("Invalid offer status transition.");
 x.OfferStatus=request.OfferStatus; repo.Update(x); await uow.SaveChangesAsync(); return Map(x);
}

}
