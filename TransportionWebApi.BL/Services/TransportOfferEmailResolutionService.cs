using System.Data;
using TransportionWebApi.BL.Interfaces;
using TransportionWebApi.Core.Constants;
using TransportionWebApi.Core.Exceptions;
using TransportionWebApi.Core.Interfaces;
using TransportionWebApi.Core.Interfaces.Repositories;
using TransportionWebApi.Entities.DTOs.TransportOfferEmail;
using TransportionWebApi.Entities.Entities;
using TransportionWebApi.Entities.Enums;

namespace TransportionWebApi.BL.Services
{
    public class TransportOfferEmailResolutionService
        : ITransportOfferEmailResolutionService
    {
        private readonly IGenericRepository<TransportOfferEmail>
            _emailRepository;

        private readonly IGenericRepository<TransportOfferHistory>
            _offerRepository;

        private readonly ICurrentUserService _currentUserService;

        private readonly IUnitOfWork _unitOfWork;

        public TransportOfferEmailResolutionService(
            IGenericRepository<TransportOfferEmail> emailRepository,
            IGenericRepository<TransportOfferHistory> offerRepository,
            ICurrentUserService currentUserService,
            IUnitOfWork unitOfWork)
        {
            _emailRepository = emailRepository;
            _offerRepository = offerRepository;
            _currentUserService = currentUserService;
            _unitOfWork = unitOfWork;
        }

        public async Task<bool> ResolveAsync(
            Guid offerId,
            Guid emailId,
            ResolveTransportOfferEmailDto request,
            CancellationToken cancellationToken = default)
        {
            // Authentication

            var personnelId = _currentUserService.PersonnelId;

            if (!personnelId.HasValue ||
                personnelId.Value == Guid.Empty)
            {
                throw new UnauthorizedException(
                    "Invalid personnel identity.");
            }

            // Authorization

            if (!await _currentUserService.IsInRoleAsync("ADMIN") ||
                !await _currentUserService.HasPermissionAsync(
                    PermissionCodes.TransportOfferSend))
            {
                throw new ForbiddenException(
                    "Only authorized administrators can resolve email operations.");
            }

            // Validation

            if (offerId == Guid.Empty ||
                emailId == Guid.Empty)
            {
                throw new ValidationException(
                    "Invalid offer or email identity.");
            }

            if (!request.SmtpAccepted.HasValue)
            {
                throw new ValidationException(
                    "SMTP acceptance status is required.");
            }

            var note = request.ResolutionNote?.Trim();

            if (string.IsNullOrWhiteSpace(note) ||
                note.Length > 1000)
            {
                throw new ValidationException(
                    "A valid resolution note is required.");
            }

            await _unitOfWork.BeginTransactionAsync(
                IsolationLevel.Serializable,
                cancellationToken);

            try
            {
                // Offer

                var offer = await _offerRepository
                    .GetByIdAsync(offerId)
                    ?? throw new NotFoundException(ApiMessageKeys.NotFound, ApiEntityKeys.TransportOffer);

                // Email

                var email = await _emailRepository
                    .GetAsync(x =>
                        x.Id == emailId &&
                        x.TransportOfferHistoryId == offerId)
                    ?? throw new NotFoundException(ApiMessageKeys.NotFound, ApiEntityKeys.TransportOfferEmail);

                // Status validation

                if (email.Status != OfferEmailStatus.Unknown)
                {
                    throw new ConflictException(
                        "Only emails with an unknown outcome can be resolved.");
                }

                // Resolve email status

                email.Status = request.SmtpAccepted.Value
                    ? OfferEmailStatus.Sent
                    : OfferEmailStatus.Failed;

                email.ResolvedDate = DateTime.UtcNow;

                email.ResolvedBy = personnelId.Value;

                email.ResolutionNote = note;

                email.UpdatedBy = personnelId.Value;

                _emailRepository.Update(email);

                // Synchronize offer status

                if (request.SmtpAccepted.Value &&
                    offer.OfferStatus == OfferStatus.Draft)
                {
                    offer.OfferStatus = OfferStatus.Sent;

                    offer.UpdatedBy = personnelId.Value;

                    _offerRepository.Update(offer);
                }

                await _unitOfWork.SaveChangesAsync(
                    cancellationToken);

                await _unitOfWork.CommitTransactionAsync(
                    cancellationToken);

                return true;
            }
            catch
            {
                await _unitOfWork.RollbackTransactionAsync(
                    CancellationToken.None);

                throw;
            }
        }
    }
}