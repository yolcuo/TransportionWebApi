using TransportionWebApi.BL.Models;

namespace TransportionWebApi.BL.Interfaces
{
    public interface IPdfService
    {
        byte[] GenerateOfferPdf(OfferSnapshot snapshot);
    }
}