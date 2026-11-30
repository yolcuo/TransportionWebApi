using TransportionWebApi.BL.Interfaces;
using TransportionWebApi.Core.Exceptions;

namespace TransportionWebApi.BL.Services
{
    public class UnavailableDistanceService : IDistanceService
    {
        public Task<decimal> GetDistanceKmAsync(decimal originLatitude, decimal originLongitude, decimal destinationLatitude, decimal destinationLongitude)
        {
            throw new BusinessException("Road distance provider is not configured.");
        }
    }
}
