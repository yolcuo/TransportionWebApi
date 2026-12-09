namespace TransportionWebApi.BL.Models
{
    public class OfferItemSnapshot
    {
        public string Name { get; set; } = string.Empty;

        public int Quantity { get; set; }

        public decimal? Width { get; set; }

        public decimal? Height { get; set; }

        public decimal? Depth { get; set; }

        public decimal? Volume { get; set; }

        public decimal? Weight { get; set; }

        public bool RequiresAssembly { get; set; }

        public bool RequiresDisassembly { get; set; }
    }
}