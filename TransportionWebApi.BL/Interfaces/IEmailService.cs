using TransportionWebApi.BL.Models;

namespace TransportionWebApi.BL.Interfaces
{
    public interface IEmailService
    {
        Task SendAsync(
            EmailMessage message,
            CancellationToken cancellationToken = default);
    }
}