namespace TransportionWebApi.Entities.Entities
{
    public class Company : BaseEntity
    {
        public string Name { get; set; } = string.Empty;
        public string Code { get; set; } = string.Empty;

        public string? TaxNo { get; set; }
        public string? TaxOffice { get; set; }

        public string? Telephone { get; set; }
        public string? Email { get; set; }

        // Navigation Properties
        public ICollection<CompanyAddress> Addresses { get; set; }
            = new List<CompanyAddress>();
    }
}