using TransportionWebApi.Entities.DTOs.Common;
using TransportionWebApi.Entities.Enums;

namespace TransportionWebApi.Entities.DTOs.Customer
{
    public class CustomerDto : BaseDto
    {
        public CustomerType CustomerType { get; set; }

        public string? FirstName { get; set; }

        public string? LastName { get; set; }

        public string? GovernmentId { get; set; }

        public string? PassportNo { get; set; }

        public string? TaxNo { get; set; }

        public Gender? Gender { get; set; }

        public DateTime? BirthDay { get; set; }

        public string? CompanyName { get; set; }

        public string? TaxOffice { get; set; }

        public string? DialCode1 { get; set; }

        public string? Telephone1 { get; set; }

        public string? Mail1 { get; set; }

        public string? DialCode2 { get; set; }

        public string? Telephone2 { get; set; }

        public string? Mail2 { get; set; }

        public string FullName =>
            $"{FirstName} {LastName}".Trim();

        public string DisplayName =>
            CustomerType == CustomerType.Corporate
                ? CompanyName ?? string.Empty
                : FullName;
        public string? Telephone1CallUri { get; set; }

        public string? Telephone2CallUri { get; set; }
    }
}