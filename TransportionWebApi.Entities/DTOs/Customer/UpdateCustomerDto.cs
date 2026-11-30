using System.ComponentModel.DataAnnotations;
using TransportionWebApi.Entities.Enums;

namespace TransportionWebApi.Entities.DTOs.Customer
{
    public class UpdateCustomerDto
    {
        [Required]
        public CustomerType CustomerType { get; set; }

        [MaxLength(100)]
        public string? FirstName { get; set; }

        [MaxLength(100)]
        public string? LastName { get; set; }

        [MaxLength(50)]
        public string? GovernmentId { get; set; }

        [MaxLength(50)]
        public string? PassportNo { get; set; }

        [MaxLength(50)]
        public string? TaxNo { get; set; }

        public Gender? Gender { get; set; }

        public DateTime? BirthDay { get; set; }

        [MaxLength(250)]
        public string? CompanyName { get; set; }

        [MaxLength(150)]
        public string? TaxOffice { get; set; }

        [MaxLength(10)]
        public string? DialCode1 { get; set; }

        [MaxLength(30)]
        public string? Telephone1 { get; set; }

        [EmailAddress]
        [MaxLength(254)]
        public string? Mail1 { get; set; }

        [MaxLength(10)]
        public string? DialCode2 { get; set; }

        [MaxLength(30)]
        public string? Telephone2 { get; set; }

        [EmailAddress]
        [MaxLength(254)]
        public string? Mail2 { get; set; }
    }
}