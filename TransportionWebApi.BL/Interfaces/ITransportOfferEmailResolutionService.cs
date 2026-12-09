using TransportionWebApi.Entities.DTOs.TransportOfferEmail;

namespace TransportionWebApi.BL.Interfaces
{
    public interface ITransportOfferEmailResolutionService
    {
        Task<bool> ResolveAsync(
            Guid offerId,
            Guid emailId,
            ResolveTransportOfferEmailDto request,
            CancellationToken cancellationToken = default);
    }
}