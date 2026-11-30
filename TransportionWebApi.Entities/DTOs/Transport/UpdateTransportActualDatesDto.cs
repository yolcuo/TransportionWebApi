using System;
using System.ComponentModel.DataAnnotations;

namespace TransportionWebApi.Entities.DTOs.Transport
{
    public class UpdateTransportActualDatesDto
    {
        public DateTime? ActualPickupDate { get; set; }

        public DateTime? ActualDeliveryDate { get; set; }

    }
}
