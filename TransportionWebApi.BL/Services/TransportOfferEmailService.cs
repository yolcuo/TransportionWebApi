using Microsoft.Extensions.Options;
using MimeKit;
using System.Data;
using System.Text.Json;
using TransportionWebApi.BL.Exceptions;
using TransportionWebApi.BL.Interfaces;
using TransportionWebApi.BL.Models;
using TransportionWebApi.BL.Options;
using TransportionWebApi.Core.Constants;
using TransportionWebApi.Core.Exceptions;
using TransportionWebApi.Core.Interfaces;
using TransportionWebApi.Core.Interfaces.Repositories;
using TransportionWebApi.Entities.DTOs.TransportOfferEmail;
using TransportionWebApi.Entities.Entities;
using TransportionWebApi.Entities.Enums;

namespace TransportionWebApi.BL.Services
{
    public class TransportOfferEmailService
        : ITransportOfferEmailService
    {
        private readonly IGenericRepository<TransportOfferEmail>
            _offerEmail;

        private readonly IGenericRepository<TransportOfferHistory>
            _offerHistory;

        private readonly IGenericRepository<TransportOfferDocument>
            _offerDocument;

        private readonly IGenericRepository<Transport>
            _transport;

        private readonly IGenericRepository<Customer>
            _customer;

        private readonly IEmailService _emailService;

        private readonly IUnitOfWork _unitOfWork;

        private readonly ICurrentUserService _currentUser;

        private readonly SmtpOptions _smtpOptions;

        public TransportOfferEmailService(
            IGenericRepository<TransportOfferEmail> offerEmail,
            IGenericRepository<TransportOfferHistory> offerHistory,
            IGenericRepository<TransportOfferDocument> offerDocument,
            IGenericRepository<Transport> transport,
            IGenericRepository<Customer> customer,
            IEmailService emailService,
            IUnitOfWork unitOfWork,
            ICurrentUserService currentUser,
            IOptions<SmtpOptions> smtpOptions)
        {
            _offerEmail = offerEmail;
            _offerHistory = offerHistory;
            _offerDocument = offerDocument;
            _transport = transport;
            _customer = customer;
            _emailService = emailService;
            _unitOfWork = unitOfWork;
            _currentUser = currentUser;
            _smtpOptions = smtpOptions.Value;
        }

        #region Send Email

        public async Task<TransportOfferEmailDto> SendAsync(
            Guid offerId,
            SendTransportOfferEmailDto request,
            CancellationToken cancellationToken = default)
        {
            ArgumentNullException.ThrowIfNull(request);

            ValidateRequest(offerId, request);

            var personnelId = _currentUser.PersonnelId
                ?? throw new UnauthorizedException(
                    ApiMessageKeys.InvalidPersonnelIdentity);

            var recipientEmail =
                request.RecipientEmail.Trim();

            TransportOfferHistory offer;
            TransportOfferEmail email;
            TransportOfferDocument document;
            OfferSnapshot snapshot;

            await _unitOfWork.BeginTransactionAsync(
                IsolationLevel.Serializable,
                cancellationToken);

            try
            {
                offer =
                    await _offerHistory.GetByIdAsync(offerId)
                    ?? throw new NotFoundException(ApiMessageKeys.EntityNotFound, ApiEntityKeys.TransportOffer);

                // Idempotency control

                var existing =
                    await _offerEmail.GetByIdAsync(
                        request.RequestId);

                if (existing != null)
                {
                    if (existing.TransportOfferHistoryId != offerId ||
                        !string.Equals(
                            existing.RecipientEmail,
                            recipientEmail,
                            StringComparison.OrdinalIgnoreCase) ||
                        (!string.IsNullOrWhiteSpace(request.Subject) &&
                            existing.Subject != request.Subject.Trim()) ||
                        (!string.IsNullOrWhiteSpace(request.Body) &&
                            existing.Body != request.Body.Trim()))
                    {
                        throw new ConflictException(
                            ApiMessageKeys.EmailRequestIdInUse);
                    }

                    await _unitOfWork.CommitTransactionAsync(
                        cancellationToken);

                    return Map(existing);
                }

                if (!_smtpOptions.Enabled)
                {
                    throw new BusinessException(
                        ApiMessageKeys.EmailSendingDisabled);
                }

                if (offer.OfferStatus != OfferStatus.Draft &&
                    offer.OfferStatus != OfferStatus.Sent)
                {
                    throw new ConflictException(
                        ApiMessageKeys.OfferCannotBeSent);
                }

                var transport =
                    await _transport.GetByIdAsync(
                        offer.TransportId)
                    ?? throw new NotFoundException(
                        ApiMessageKeys.EntityNotFound, ApiEntityKeys.Transport);

                if (transport.Status == TransportStatus.Completed ||
                    transport.Status == TransportStatus.Cancelled)
                {
                    throw new ConflictException(
                        ApiMessageKeys.TransportClosed);
                }

                var customer =
                    await _customer.GetByIdAsync(
                        transport.CustomerId)
                    ?? throw new NotFoundException(ApiMessageKeys.EntityNotFound, ApiEntityKeys.Customer);

                if (!EmailMatches(
                        customer.Mail1,
                        recipientEmail) &&
                    !EmailMatches(
                        customer.Mail2,
                        recipientEmail))
                {
                    throw new ValidationException(
                        ApiMessageKeys.RecipientMustBelongToCustomer);
                }

                document = await _offerDocument.GetAsync(x =>
                    x.TransportOfferHistoryId == offerId)
                    ?? throw new ConflictException(
                        ApiMessageKeys.OfferPdfMissing);

                if (document.PdfContent.Length == 0)
                {
                    throw new ConflictException(
                        ApiMessageKeys.OfferPdfEmpty);
                }

                snapshot =
                    JsonSerializer.Deserialize<OfferSnapshot>(
                        document.SnapshotJson)
                    ?? throw new ConflictException(
                        ApiMessageKeys.OfferSnapshotMissing);

                if (snapshot.OfferId != offer.Id ||
                    snapshot.TransportId != transport.Id ||
                    snapshot.OfferedAmount != offer.OfferedAmount)
                {
                    throw new ConflictException(
                        ApiMessageKeys.OfferSnapshotInconsistent);
                }

                if (string.IsNullOrWhiteSpace(
                        snapshot.IssuerAddress) ||
                    snapshot.IssuerAddress ==
                        "YOUR_COMPANY_ADDRESS")
                {
                    throw new ConflictException(
                        ApiMessageKeys.CompanyInformationIncomplete);
                }

                // Prevent concurrent or uncertain submissions.

                var hasUnresolvedEmail =
                    await _offerEmail.AnyAsync(x =>
                        x.TransportOfferHistoryId == offerId &&
                        (
                            x.Status == OfferEmailStatus.Pending ||
                            x.Status == OfferEmailStatus.Sending ||
                            x.Status == OfferEmailStatus.Unknown
                        ));

                if (hasUnresolvedEmail)
                {
                    throw new ConflictException(
                        ApiMessageKeys.UnresolvedEmailSubmission);
                }

                var subject =
                    string.IsNullOrWhiteSpace(request.Subject)
                        ? BuildDefaultSubject(snapshot)
                        : request.Subject.Trim();

                var body =
                    string.IsNullOrWhiteSpace(request.Body)
                        ? BuildDefaultBody(snapshot)
                        : request.Body.Trim();

                if (subject.Length > 500 ||
                    body.Length > 10000 ||
                    subject.Contains('\r') ||
                    subject.Contains('\n'))
                {
                    throw new ValidationException(
                        ApiMessageKeys.InvalidEmailContent);
                }

                email = new TransportOfferEmail
                {
                    Id = request.RequestId,

                    TransportOfferHistoryId = offer.Id,

                    RecipientEmail = recipientEmail,

                    Subject = subject,

                    Body = body,

                    Status = OfferEmailStatus.Sending,

                    CreatedDate = DateTime.UtcNow,

                    CreatedBy = personnelId
                };

                await _offerEmail.AddAsync(email);

                await _unitOfWork.SaveChangesAsync(
                    cancellationToken);

                await _unitOfWork.CommitTransactionAsync(
                    cancellationToken);
            }
            catch
            {
                await _unitOfWork.RollbackTransactionAsync(
                    CancellationToken.None);

                throw;
            }

            // SMTP communication must remain outside
            // the database transaction.

            try
            {
                await _emailService.SendAsync(
                    new EmailMessage
                    {
                        RecipientEmail = recipientEmail,

                        RecipientName = snapshot.CustomerName,

                        Subject = email.Subject,

                        Body = email.Body,

                        IsHtml = false,

                        Attachments = new List<EmailAttachment>
                        {
                            new EmailAttachment
                            {
                                FileName = document.FileName,

                                ContentType = "application/pdf",

                                Content = document.PdfContent
                            }
                        }
                    },
                    cancellationToken);

                email.Status = OfferEmailStatus.Sent;

                email.SentDate = DateTime.UtcNow;

                email.ErrorMessage = null;
            }
            catch (EmailSendException exception)
            {
                email.Status = exception.IsOutcomeUnknown
                    ? OfferEmailStatus.Unknown
                    : OfferEmailStatus.Failed;

                email.ErrorMessage = exception.IsOutcomeUnknown
                    ? "Email delivery outcome could not be confirmed."
                    : "Email could not be sent.";
            }
            catch (Exception)
            {
                email.Status = OfferEmailStatus.Unknown;

                email.ErrorMessage =
                    "Email delivery outcome could not be confirmed.";
            }

            // Save the result even if the HTTP request
            // has been cancelled.

            await _unitOfWork.BeginTransactionAsync(
                IsolationLevel.Serializable,
                CancellationToken.None);

            try
            {
                email.UpdatedDate = DateTime.UtcNow;

                email.UpdatedBy = personnelId;

                _offerEmail.Update(email);

                if (email.Status == OfferEmailStatus.Sent &&
                    offer.OfferStatus == OfferStatus.Draft)
                {
                    offer.OfferStatus = OfferStatus.Sent;

                    offer.UpdatedBy = personnelId;

                    _offerHistory.Update(offer);
                }

                await _unitOfWork.SaveChangesAsync(
                    CancellationToken.None);

                await _unitOfWork.CommitTransactionAsync(
                    CancellationToken.None);
            }
            catch
            {
                await _unitOfWork.RollbackTransactionAsync(
                    CancellationToken.None);

                throw;
            }

            return Map(email);
        }

        #endregion

        #region Get Email History

        public async Task<List<TransportOfferEmailDto>>
            GetAllAsync(
                Guid offerId,
                CancellationToken cancellationToken = default)
        {
            cancellationToken.ThrowIfCancellationRequested();

            if (offerId == Guid.Empty)
            {
                throw new ValidationException(
                    ApiMessageKeys.FieldRequired, ApiFieldKeys.OfferId);
            }

            if (!await _offerHistory.AnyAsync(x =>
                x.Id == offerId))
            {
                throw new NotFoundException(ApiMessageKeys.EntityNotFound, ApiEntityKeys.TransportOffer);
            }

            var emails =
                await _offerEmail.GetAllAsync(x =>
                    x.TransportOfferHistoryId == offerId);

            return emails
                .OrderByDescending(x => x.CreatedDate)
                .ThenByDescending(x => x.Id)
                .Select(Map)
                .ToList();
        }

        #endregion

        #region Validation

        private static void ValidateRequest(
            Guid offerId,
            SendTransportOfferEmailDto request)
        {
            if (offerId == Guid.Empty)
            {
                throw new ValidationException(
                    ApiMessageKeys.FieldRequired, ApiFieldKeys.OfferId);
            }

            if (request.RequestId == Guid.Empty)
            {
                throw new ValidationException(
                    ApiMessageKeys.FieldRequired, ApiFieldKeys.RequestId);
            }

            if (string.IsNullOrWhiteSpace(
                    request.RecipientEmail) ||
                request.RecipientEmail.Length > 254 ||
                !MailboxAddress.TryParse(
                    request.RecipientEmail.Trim(),
                    out var recipient) ||
                !string.Equals(
                    recipient.Address,
                    request.RecipientEmail.Trim(),
                    StringComparison.OrdinalIgnoreCase))
            {
                throw new ValidationException(
                    ApiValidationKeys.RecipientEmailEmail);
            }

            if (request.Subject?.Length > 500 ||
                request.Subject?.Contains('\r') == true ||
                request.Subject?.Contains('\n') == true)
            {
                throw new ValidationException(
                    ApiMessageKeys.InvalidFieldValue, ApiFieldKeys.Subject);
            }

            if (request.Body?.Length > 10000)
            {
                throw new ValidationException(
                    ApiMessageKeys.EmailBodyTooLong);
            }
        }

        private static bool EmailMatches(
            string? customerEmail,
            string recipientEmail)
        {
            return !string.IsNullOrWhiteSpace(customerEmail) &&
                string.Equals(
                    customerEmail.Trim(),
                    recipientEmail,
                    StringComparison.OrdinalIgnoreCase);
        }

        #endregion

        #region Email Templates

        private static string BuildDefaultSubject(
            OfferSnapshot snapshot)
        {
            return $"Ihr Umzugsangebot - " +
                   $"{snapshot.TransportNumber}";
        }

        private static string BuildDefaultBody(
            OfferSnapshot snapshot)
        {
            return
                $"Guten Tag {snapshot.CustomerName},\n\n" +

                "vielen Dank für Ihre Anfrage.\n\n" +

                "Anbei erhalten Sie Ihr persönliches " +
                "Umzugsangebot als PDF-Datei.\n\n" +

                "Bei Fragen stehen wir Ihnen gerne " +
                "zur Verfügung.\n\n" +

                $"Mit freundlichen Grüßen\n" +
                $"{snapshot.IssuerName}";
        }

        #endregion

        #region Mapping

        private static TransportOfferEmailDto Map(
            TransportOfferEmail entity)
        {
            return new TransportOfferEmailDto
            {
                Id = entity.Id,

                TransportOfferHistoryId =
                    entity.TransportOfferHistoryId,

                RecipientEmail = entity.RecipientEmail,

                Subject = entity.Subject,

                Body = entity.Body,

                Status = entity.Status,

                SentDate = entity.SentDate,

                ErrorMessage = entity.ErrorMessage,

                CreatedDate = entity.CreatedDate,

                CreatedBy = entity.CreatedBy,

                UpdatedDate = entity.UpdatedDate,

                UpdatedBy = entity.UpdatedBy,
                ResolvedDate = entity.ResolvedDate,
                ResolvedBy = entity.ResolvedBy,
                ResolutionNote = entity.ResolutionNote,
            };
        }

        #endregion
    }
}