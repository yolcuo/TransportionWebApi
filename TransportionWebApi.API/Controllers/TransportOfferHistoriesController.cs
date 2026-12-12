using Microsoft.Extensions.Localization;
using Microsoft.AspNetCore.Mvc;
using TransportionWebApi.API.Authorization;
using TransportionWebApi.BL.Interfaces;
using TransportionWebApi.Core.Constants;
using TransportionWebApi.Core.Exceptions;
using TransportionWebApi.Core.Models.Pagination;
using TransportionWebApi.Core.Responses;
using TransportionWebApi.Entities.DTOs.TransportOfferHistory;
using TransportionWebApi.Entities.DTOs.TransportOfferDocument;
using TransportionWebApi.Entities.DTOs.TransportOfferEmail;
using TransportionWebApi.Entities.Enums;

namespace TransportionWebApi.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TransportOfferHistoriesController : ControllerBase
    {
        private readonly ITransportOfferHistoryService _service;
        private readonly ITransportOfferDocumentService _documentService;
        private readonly ITransportOfferEmailService _emailService;
        private readonly ITransportOfferEmailResolutionService _emailResolutionService;
        private readonly IStringLocalizer<ApiMessages> _localizer;

        public TransportOfferHistoriesController(
            ITransportOfferHistoryService service,
            ITransportOfferDocumentService documentService,
            ITransportOfferEmailService emailService,
            ITransportOfferEmailResolutionService emailResolutionService,
            IStringLocalizer<ApiMessages> localizer)
        {
            _service = service;
            _documentService = documentService;
            _emailService = emailService;
            _emailResolutionService = emailResolutionService;
            _localizer = localizer;
        }

        #region Offer

        [HasPermission(PermissionCodes.TransportOfferView)]
        [HttpGet("{id:guid}")]
        public async Task<IActionResult> GetById(Guid id)
        {
            var result = await _service.GetByIdAsync(id);

            if (result == null)
            {
                throw new NotFoundException(
                    ApiMessageKeys.EntityNotFound,
                    ApiEntityKeys.TransportOffer);
            }

            return Ok(
                ApiResponse<TransportOfferHistoryDto>.Ok(
                    result,
                    ApiMessageKeys.Success));
        }

        [HasPermission(PermissionCodes.TransportOfferView)]
        [HttpGet]
        public async Task<IActionResult> GetAll(
            [FromQuery] Guid transportId)
        {
            var result = await _service.GetAllAsync(transportId);

            return Ok(
                ApiResponse<List<TransportOfferHistoryDto>>.Ok(
                    result,
                    ApiMessageKeys.Success));
        }

        [HasPermission(PermissionCodes.TransportOfferCreate)]
        [HttpPost]
        public async Task<IActionResult> Create(
            [FromBody] CreateTransportOfferHistoryDto request)
        {
            var result = await _service.AddAsync(request);

            return CreatedAtAction(
                nameof(GetById),
                new { id = result.Id },
                ApiResponse<TransportOfferHistoryDto>.Ok(
                    result,
                    ApiMessageKeys.TransportOfferCreated));
        }

        [DynamicPermission]
        [HttpPut("{id:guid}/status")]
        public async Task<IActionResult> UpdateStatus(
            Guid id,
            [FromBody] UpdateOfferStatusDto request)
        {
            var result = await _service.UpdateStatusAsync(
                id,
                request);

            if (result == null)
            {
                throw new NotFoundException(
                    ApiMessageKeys.EntityNotFound,
                    ApiEntityKeys.TransportOffer);
            }

            return Ok(
                ApiResponse<TransportOfferHistoryDto>.Ok(
                    result,
                    ApiMessageKeys.TransportOfferStatusUpdated));
        }

        [HasPermission(PermissionCodes.TransportOfferView)]
        [HttpGet("paged")]
        public async Task<IActionResult> GetPaged(
            [FromQuery] TransportOfferHistoryListRequest request,
            CancellationToken cancellationToken)
        {
            var result = await _service.GetPagedAsync(
                request,
                cancellationToken);

            return Ok(
                ApiResponse<PagedResult<TransportOfferHistoryDto>>.Ok(
                    result,
                    ApiMessageKeys.Success));
        }

        #endregion

        #region Document

        [HasPermission(PermissionCodes.TransportOfferView)]
        [ResponseCache(
            NoStore = true,
            Location = ResponseCacheLocation.None)]
        [HttpGet("{id:guid}/document")]
        public async Task<IActionResult> GetDocument(Guid id)
        {
            var result = await _documentService.GetByOfferIdAsync(id);

            if (result == null)
            {
                throw new NotFoundException(
                    ApiMessageKeys.EntityNotFound,
                    ApiEntityKeys.TransportOfferDocument);
            }

            return Ok(
                ApiResponse<TransportOfferDocumentDto>.Ok(
                    result,
                    ApiMessageKeys.Success));
        }

        [HasPermission(PermissionCodes.TransportOfferView)]
        [ResponseCache(
            NoStore = true,
            Location = ResponseCacheLocation.None)]
        [HttpGet("{id:guid}/pdf")]
        public async Task<IActionResult> DownloadPdf(Guid id)
        {
            var result = await _documentService.GetPdfAsync(id);

            if (result == null)
            {
                throw new NotFoundException(
                    ApiMessageKeys.EntityNotFound,
                    ApiEntityKeys.TransportOfferDocument);
            }

            return File(
                result.Content,
                result.ContentType,
                result.FileName);
        }

        #endregion

        #region Email

        [HasPermission(PermissionCodes.TransportOfferSend)]
        [ResponseCache(
            NoStore = true,
            Location = ResponseCacheLocation.None)]
        [HttpPost("{id:guid}/send-email")]
        public async Task<IActionResult> SendEmail(
            Guid id,
            [FromBody] SendTransportOfferEmailDto request,
            CancellationToken cancellationToken)
        {
            var result = await _emailService.SendAsync(
                id,
                request,
                cancellationToken);

            LocalizeEmailError(result);

            var message = result.Status switch
            {
                OfferEmailStatus.Sent =>
                    ApiMessageKeys.OfferEmailSent,

                OfferEmailStatus.Failed =>
                    ApiMessageKeys.OfferEmailFailed,

                OfferEmailStatus.Unknown =>
                    ApiMessageKeys.OfferEmailUnknown,

                OfferEmailStatus.Sending =>
                    ApiMessageKeys.OfferEmailSending,

                OfferEmailStatus.Pending =>
                    ApiMessageKeys.OfferEmailPending,

                _ =>
                    ApiMessageKeys.OfferEmailProcessed
            };

            return Ok(
                ApiResponse<TransportOfferEmailDto>.Ok(
                    result,
                    message));
        }

        [HasPermission(PermissionCodes.TransportOfferView)]
        [ResponseCache(
            NoStore = true,
            Location = ResponseCacheLocation.None)]
        [HttpGet("{id:guid}/emails")]
        public async Task<IActionResult> GetEmails(
            Guid id,
            CancellationToken cancellationToken)
        {
            var result = await _emailService.GetAllAsync(
                id,
                cancellationToken);

            foreach (var email in result)
                LocalizeEmailError(email);

            return Ok(
                ApiResponse<List<TransportOfferEmailDto>>.Ok(
                    result,
                    ApiMessageKeys.Success));
        }

        [HasPermission(PermissionCodes.TransportOfferSend)]
        [ResponseCache(
            NoStore = true,
            Location = ResponseCacheLocation.None)]
        [HttpPut("{id:guid}/emails/{emailId:guid}/resolve")]
        public async Task<IActionResult> ResolveEmail(
            Guid id,
            Guid emailId,
            [FromBody] ResolveTransportOfferEmailDto request,
            CancellationToken cancellationToken)
        {
            var result = await _emailResolutionService.ResolveAsync(
                id,
                emailId,
                request,
                cancellationToken);

            return Ok(
                ApiResponse<bool>.Ok(
                    result,
                    ApiMessageKeys.OfferEmailStatusUpdated));
        }

        private void LocalizeEmailError(TransportOfferEmailDto email)
        {
            if (string.IsNullOrWhiteSpace(email.ErrorMessage))
                return;

            // These are persisted diagnostic messages, not user notes.
            // Do not write translations to the database.
            var key = email.ErrorMessage switch
            {
                "Email delivery outcome could not be confirmed." =>
                    ApiMessageKeys.OfferEmailUnknown,
                "Email could not be sent." =>
                    ApiMessageKeys.OfferEmailFailed,
                _ => ApiMessageKeys.OfferEmailErrorRecorded
            };

            email.ErrorMessage = _localizer[key].Value;
        }

        #endregion
    }
}