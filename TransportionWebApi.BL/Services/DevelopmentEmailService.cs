using TransportionWebApi.BL.Exceptions;
using TransportionWebApi.BL.Interfaces;
using TransportionWebApi.BL.Models;
using TransportionWebApi.Core.Exceptions;

namespace TransportionWebApi.BL.Services
{
    public class DevelopmentEmailService : IEmailService
    {
        public Task SendAsync(
            EmailMessage message,
            CancellationToken cancellationToken = default)
        {
            cancellationToken.ThrowIfCancellationRequested();

            var subject = message.Subject ?? string.Empty;

            // Simulate a definite SMTP failure

            if (subject.StartsWith(
                "[TEST-FAIL]",
                StringComparison.OrdinalIgnoreCase))
            {
                throw new EmailSendException(
                    "Simulated SMTP failure.",
                    false);
            }

            // Simulate an unknown delivery outcome

            if (subject.StartsWith(
                "[TEST-UNKNOWN]",
                StringComparison.OrdinalIgnoreCase))
            {
                throw new EmailSendException(
                    "Simulated unknown SMTP outcome.",
                    true);
            }

            // Simulate successful SMTP acceptance

            return Task.CompletedTask;
        }
    }
}