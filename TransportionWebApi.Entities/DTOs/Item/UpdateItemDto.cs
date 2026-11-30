using System;
using System.ComponentModel.DataAnnotations;

namespace TransportionWebApi.Entities.DTOs.Item
{
    public class UpdateItemDto
    {
        [Required]
        [MaxLength(200)]
        public string Name { get; set; } = string.Empty;

        [Required]
        [MaxLength(50)]
        public string Code { get; set; } = string.Empty;

        [Required]
        public Guid CategoryId { get; set; }

        [Range(typeof(decimal), "0", "999999999999.99")]
        public decimal DefaultWidth { get; set; }

        [Range(typeof(decimal), "0", "999999999999.99")]
        public decimal DefaultHeight { get; set; }

        [Range(typeof(decimal), "0", "999999999999.99")]
        public decimal DefaultDepth { get; set; }

        [Range(typeof(decimal), "0", "999999999999.99")]
        public decimal DefaultVolume { get; set; }

        [Range(typeof(decimal), "0", "999999999999.99")]
        public decimal DefaultWeight { get; set; }

        [Range(typeof(decimal), "0", "999999999999.99")]
        public decimal DefaultPrice { get; set; }

        public bool CanBeAssembled { get; set; }

        public bool CanBeDisassembled { get; set; }

        [Range(typeof(decimal), "0", "999999999999.99")]
        public decimal DefaultAssemblyPrice { get; set; }

        [Range(typeof(decimal), "0", "999999999999.99")]
        public decimal DefaultDisassemblyPrice { get; set; }

    }
}
