using TransportionWebApi.Core.Constants;
using System;
using System.ComponentModel.DataAnnotations;

namespace TransportionWebApi.Entities.DTOs.PriceCalculation
{
    public class CalculatePriceDto
    {
        [Required(ErrorMessage = ApiValidationKeys.TransportIdRequired)]
        public Guid TransportId { get; set; }

    }
}
