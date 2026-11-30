using System;
using TransportionWebApi.Entities.DTOs.Common;

namespace TransportionWebApi.Entities.DTOs.Item
{
    public class ItemDto : BaseDto
    {
        public string Name { get; set; } = string.Empty;

        public string Code { get; set; } = string.Empty;

        public Guid CategoryId { get; set; }

        public decimal DefaultWidth { get; set; }

        public decimal DefaultHeight { get; set; }

        public decimal DefaultDepth { get; set; }

        public decimal DefaultVolume { get; set; }

        public decimal DefaultWeight { get; set; }

        public decimal DefaultPrice { get; set; }

        public bool CanBeAssembled { get; set; }

        public bool CanBeDisassembled { get; set; }

        public decimal DefaultAssemblyPrice { get; set; }

        public decimal DefaultDisassemblyPrice { get; set; }

        public string CategoryName { get; set; } = string.Empty;

    }
}
