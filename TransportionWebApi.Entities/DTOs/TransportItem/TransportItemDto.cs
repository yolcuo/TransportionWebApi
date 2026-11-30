using System;
using TransportionWebApi.Entities.DTOs.Common;

namespace TransportionWebApi.Entities.DTOs.TransportItem
{
    public class TransportItemDto : BaseDto
    {
        public Guid TransportId { get; set; }

        public Guid ItemId { get; set; }

        public int Quantity { get; set; } = 1;

        public decimal Width { get; set; }

        public decimal Height { get; set; }

        public decimal Depth { get; set; }

        public decimal Volume { get; set; }

        public decimal Weight { get; set; }

        public decimal UnitPrice { get; set; }

        public decimal CalculatedAmount { get; set; }

        public bool RequiresAssembly { get; set; }

        public bool RequiresDisassembly { get; set; }

        public decimal AssemblyAmount { get; set; }

        public decimal DisassemblyAmount { get; set; }

        public string Name { get; set; } = string.Empty;

    }
}
