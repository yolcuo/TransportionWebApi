using TransportionWebApi.Core.Constants;
using System;
using System.ComponentModel.DataAnnotations;
using TransportionWebApi.Entities.Enums;

namespace TransportionWebApi.Entities.DTOs.TransportOfferHistory
{
    public class UpdateOfferStatusDto
    {
        [Required(ErrorMessage = ApiValidationKeys.OfferStatusRequired)]
        public OfferStatus OfferStatus { get; set; }

    }
}
