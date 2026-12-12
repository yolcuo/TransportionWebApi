using TransportionWebApi.Core.Constants;
using System.ComponentModel.DataAnnotations;
using TransportionWebApi.Entities.Enums;

namespace TransportionWebApi.Entities.DTOs.Customer
{
    public class UpdateCustomerDto
    {
        [Required(ErrorMessage = ApiValidationKeys.CustomerTypeRequired)]
        public CustomerType CustomerType { get; set; }

        [MaxLength(100, ErrorMessage = ApiValidationKeys.FirstNameMaxLength100)]
        public string? FirstName { get; set; }

        [MaxLength(100, ErrorMessage = ApiValidationKeys.LastNameMaxLength100)]
        public string? LastName { get; set; }

        [MaxLength(50, ErrorMessage = ApiValidationKeys.GovernmentIdMaxLength50)]
        public string? GovernmentId { get; set; }

        [MaxLength(50, ErrorMessage = ApiValidationKeys.PassportNoMaxLength50)]
        public string? PassportNo { get; set; }

        [MaxLength(50, ErrorMessage = ApiValidationKeys.TaxNoMaxLength50)]
        public string? TaxNo { get; set; }

        public Gender? Gender { get; set; }

        public DateTime? BirthDay { get; set; }

        [MaxLength(250, ErrorMessage = ApiValidationKeys.CompanyNameMaxLength250)]
        public string? CompanyName { get; set; }

        [MaxLength(150, ErrorMessage = ApiValidationKeys.TaxOfficeMaxLength150)]
        public string? TaxOffice { get; set; }

        [MaxLength(10, ErrorMessage = ApiValidationKeys.DialCode1MaxLength10)]
        public string? DialCode1 { get; set; }

        [MaxLength(30, ErrorMessage = ApiValidationKeys.Telephone1MaxLength30)]
        public string? Telephone1 { get; set; }

        [EmailAddress(ErrorMessage = ApiValidationKeys.Mail1Email)]
        [MaxLength(254, ErrorMessage = ApiValidationKeys.Mail1MaxLength254)]
        public string? Mail1 { get; set; }

        [MaxLength(10, ErrorMessage = ApiValidationKeys.DialCode2MaxLength10)]
        public string? DialCode2 { get; set; }

        [MaxLength(30, ErrorMessage = ApiValidationKeys.Telephone2MaxLength30)]
        public string? Telephone2 { get; set; }

        [EmailAddress(ErrorMessage = ApiValidationKeys.Mail2Email)]
        [MaxLength(254, ErrorMessage = ApiValidationKeys.Mail2MaxLength254)]
        public string? Mail2 { get; set; }
    }
}