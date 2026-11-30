using TransportionWebApi.Entities.Enums;

namespace TransportionWebApi.Entities.Entities
{
    public class Customer : BaseEntity
    {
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

        public CustomerType CustomerType { get; set; }

        // Navigation Properties
        public ICollection<CustomerAddress> Addresses { get; set; }
            = new List<CustomerAddress>();
    }
}