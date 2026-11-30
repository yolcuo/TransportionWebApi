using TransportionWebApi.Entities.DTOs.Common;

namespace TransportionWebApi.Entities.DTOs.City
{
    public class CityDto : BaseDto
    {
        public string CityName { get; set; } = string.Empty;

        public Guid CountryId { get; set; }

        public string CountryName { get; set; } = string.Empty;

        public string CountryCode { get; set; } = string.Empty;
    }
}