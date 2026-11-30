using TransportionWebApi.Entities.DTOs.Common;

namespace TransportionWebApi.Entities.DTOs.Country
{
    public class CountryDto : BaseDto
    {
        public string CountryName { get; set; } = string.Empty;

        public string CountryCode { get; set; } = string.Empty;
    }
}