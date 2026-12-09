using TransportionWebApi.BL.Models;
using TransportionWebApi.Entities.DTOs.TransportOfferDocument;
using TransportionWebApi.Entities.Entities;

namespace TransportionWebApi.BL.Interfaces
{
    public interface ITransportOfferDocumentService
    {
        Task<TransportOfferDocument> CreateAsync(
            TransportOfferHistory offer,
            CancellationToken cancellationToken = default);

        Task<TransportOfferDocumentDto?> GetByOfferIdAsync(
            Guid offerId,
            CancellationToken cancellationToken = default);

        Task<OfferPdfFile?> GetPdfAsync(
            Guid offerId,
            CancellationToken cancellationToken = default);
    }
}