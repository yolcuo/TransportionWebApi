using System;
using System.ComponentModel.DataAnnotations;
using TransportionWebApi.Entities.Enums;

namespace TransportionWebApi.Entities.DTOs.TransportOfferHistory
{
    public class UpdateOfferStatusDto
    {
        [Required]
        public OfferStatus OfferStatus { get; set; }

    }
}
