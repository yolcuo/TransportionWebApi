using System.ComponentModel.DataAnnotations;

namespace TransportionWebApi.Entities.DTOs.Transport
{
    public class UpdateTransportDistanceDto
    {
        [Required]
        [Range(typeof(decimal), "0", "999999",
            ParseLimitsInInvariantCulture = true,
            ConvertValueInInvariantCulture = true)]
        public decimal? CompanyPickupDistanceKm { get; set; }

        [Required]
        [Range(typeof(decimal), "0", "999999",
            ParseLimitsInInvariantCulture = true,
            ConvertValueInInvariantCulture = true)]
        public decimal? PickupDeliveryDistanceKm { get; set; }
    }
}