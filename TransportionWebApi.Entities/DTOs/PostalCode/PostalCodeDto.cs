using TransportionWebApi.Entities.DTOs.Common;

namespace TransportionWebApi.Entities.DTOs.PostalCode
{
    public class PostalCodeDto : BaseDto
    {
        public string Code { get; set; } = string.Empty;

        public Guid CityId { get; set; }

        public string CityName { get; set; } = string.Empty;

        public Guid CountryId { get; set; }

        public string CountryName { get; set; } = string.Empty;

        public string CountryCode { get; set; } = string.Empty;
    }
}