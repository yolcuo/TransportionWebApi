using System;
using System.ComponentModel.DataAnnotations;

namespace TransportionWebApi.Entities.DTOs.TransportItem
{
    public class CreateTransportItemDto
    {
        [Required]
        public Guid TransportId { get; set; }

        [Required]
        public Guid ItemId { get; set; }

        [Range(1, int.MaxValue)]
        public int Quantity { get; set; } = 1;

        [Range(typeof(decimal), "0", "999999999999.99")]
        public decimal? Width { get; set; }

        [Range(typeof(decimal), "0", "999999999999.99")]
        public decimal? Height { get; set; }

        [Range(typeof(decimal), "0", "999999999999.99")]
        public decimal? Depth { get; set; }

        [Range(typeof(decimal), "0", "999999999999.99")]
        public decimal? Volume { get; set; }

        [Range(typeof(decimal), "0", "999999999999.99")]
        public decimal? Weight { get; set; }

        public bool RequiresAssembly { get; set; }

        public bool RequiresDisassembly { get; set; }

    }
}
