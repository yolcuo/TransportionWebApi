using System;
using System.ComponentModel.DataAnnotations;

namespace TransportionWebApi.Entities.DTOs.PriceCalculation
{
    public class CalculatePriceDto
    {
        [Required]
        public Guid TransportId { get; set; }

    }
}
