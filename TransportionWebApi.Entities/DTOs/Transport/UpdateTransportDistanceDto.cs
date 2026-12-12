using TransportionWebApi.Core.Constants;
using System.ComponentModel.DataAnnotations;

namespace TransportionWebApi.Entities.DTOs.Transport
{
    public class UpdateTransportDistanceDto
    {
        [Required(ErrorMessage = ApiValidationKeys.CompanyPickupDistanceKmRequired)]
        [Range(typeof(decimal), "0", "999999",
            ParseLimitsInInvariantCulture = true,
            ConvertValueInInvariantCulture = true, ErrorMessage = ApiValidationKeys.CompanyPickupDistanceKmRange0999999)]
        public decimal? CompanyPickupDistanceKm { get; set; }

        [Required(ErrorMessage = ApiValidationKeys.PickupDeliveryDistanceKmRequired)]
        [Range(typeof(decimal), "0", "999999",
            ParseLimitsInInvariantCulture = true,
            ConvertValueInInvariantCulture = true, ErrorMessage = ApiValidationKeys.PickupDeliveryDistanceKmRange0999999)]
        public decimal? PickupDeliveryDistanceKm { get; set; }
    }
}