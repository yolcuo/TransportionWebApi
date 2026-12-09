using TransportionWebApi.Entities.DTOs.TransportOfferEmail;

namespace TransportionWebApi.BL.Interfaces
{
    public interface ITransportOfferEmailService
    {
        Task<TransportOfferEmailDto> SendAsync(
            Guid offerId,
            SendTransportOfferEmailDto request,
            CancellationToken cancellationToken = default);

        Task<List<TransportOfferEmailDto>> GetAllAsync(
            Guid offerId,
            CancellationToken cancellationToken = default);
    }
}