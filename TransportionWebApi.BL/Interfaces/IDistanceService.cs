using System.Threading.Tasks;
namespace TransportionWebApi.BL.Interfaces;
public interface IDistanceService
{
    Task<decimal> GetDistanceKmAsync(decimal originLatitude, decimal originLongitude, decimal destinationLatitude, decimal destinationLongitude);
}
