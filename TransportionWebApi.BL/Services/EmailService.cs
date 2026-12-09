using MailKit.Net.Smtp;
using MailKit.Security;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using MimeKit;
using TransportionWebApi.BL.Exceptions;
using TransportionWebApi.BL.Interfaces;
using TransportionWebApi.BL.Models;
using TransportionWebApi.BL.Options;

namespace TransportionWebApi.BL.Services
{
    public class EmailService : IEmailService
    {
        private readonly SmtpOptions _options;

        private readonly ILogger<EmailService> _logger;

        public EmailService(
            IOptions<SmtpOptions> options,
            ILogger<EmailService> logger)
        {
            _options = options.Value;
            _logger = logger;
        }

        public async Task SendAsync(
            EmailMessage message,
            CancellationToken cancellationToken = default)
        {
            ArgumentNullException.ThrowIfNull(message);

            if (!_options.Enabled)
            {
                throw new EmailSendException(
                    "Email sending is currently disabled.");
            }

            using var timeoutSource =
                CancellationTokenSource.CreateLinkedTokenSource(
                    cancellationToken);

            timeoutSource.CancelAfter(
                TimeSpan.FromSeconds(_options.TimeoutSeconds));

            var token = timeoutSource.Token;

            using var client = new SmtpClient();

            var sendStarted = false;

            try
            {
                var mimeMessage = BuildMessage(message);

                client.Timeout =
                    _options.TimeoutSeconds * 1000;

                var securityOptions =
                    _options.UseImplicitTls
                        ? SecureSocketOptions.SslOnConnect
                        : SecureSocketOptions.StartTls;

                await client.ConnectAsync(
                    _options.Host,
                    _options.Port,
                    securityOptions,
                    token);

                await client.AuthenticateAsync(
                    _options.Username,
                    _options.Password,
                    token);

                token.ThrowIfCancellationRequested();

                sendStarted = true;

                await client.SendAsync(
                    mimeMessage,
                    token);
            }
            catch (EmailSendException)
            {
                throw;
            }
            catch (SmtpCommandException exception)
                when (exception.ErrorCode ==
                        SmtpErrorCode.SenderNotAccepted ||
                      exception.ErrorCode ==
                        SmtpErrorCode.RecipientNotAccepted ||
                      exception.ErrorCode ==
                        SmtpErrorCode.MessageNotAccepted)
            {
                _logger.LogWarning(
                    "SMTP server rejected the email. StatusCode: {StatusCode}",
                    exception.StatusCode);

                throw new EmailSendException(
                    "The SMTP server rejected the email.",
                    false,
                    exception);
            }
            catch (Exception exception)
            {
                _logger.LogWarning(
                    "Email operation failed. ExceptionType: {ExceptionType}, " +
                    "SendStarted: {SendStarted}",
                    exception.GetType().Name,
                    sendStarted);

                throw new EmailSendException(
                    sendStarted
                        ? "Email delivery outcome could not be confirmed."
                        : "Email could not be sent.",
                    sendStarted,
                    exception);
            }

            // SMTP server accepted the email.
            // Disconnect errors must not mark it as failed.

            try
            {
                if (client.IsConnected)
                {
                    await client.DisconnectAsync(
                        true,
                        token);
                }
            }
            catch (Exception exception)
            {
                _logger.LogWarning(
                    "SMTP disconnect failed. ExceptionType: {ExceptionType}",
                    exception.GetType().Name);
            }
        }

        #region Message Builder

        private MimeMessage BuildMessage(
            EmailMessage message)
        {
            if (string.IsNullOrWhiteSpace(
                message.RecipientEmail))
            {
                throw new EmailSendException(
                    "Recipient email is required.");
            }

            var recipientEmail =
                message.RecipientEmail.Trim();

            if (!MailboxAddress.TryParse(
                    recipientEmail,
                    out var recipient) ||
                !string.Equals(
                    recipient.Address,
                    recipientEmail,
                    StringComparison.OrdinalIgnoreCase))
            {
                throw new EmailSendException(
                    "Recipient email is invalid.");
            }

            if (string.IsNullOrWhiteSpace(message.Subject) ||
                message.Subject.Contains('\r') ||
                message.Subject.Contains('\n'))
            {
                throw new EmailSendException(
                    "Email subject is invalid.");
            }

            var mimeMessage = new MimeMessage();

            mimeMessage.From.Add(
                new MailboxAddress(
                    _options.SenderName,
                    _options.SenderEmail));

            mimeMessage.To.Add(
                new MailboxAddress(
                    message.RecipientName ?? string.Empty,
                    recipient.Address));

            mimeMessage.Subject = message.Subject;

            var bodyBuilder = new BodyBuilder();

            if (message.IsHtml)
            {
                bodyBuilder.HtmlBody = message.Body;
            }
            else
            {
                bodyBuilder.TextBody = message.Body;
            }

            foreach (var attachment in message.Attachments)
            {
                if (string.IsNullOrWhiteSpace(
                    attachment.FileName))
                {
                    throw new EmailSendException(
                        "Attachment filename is required.");
                }

                if (attachment.Content == null ||
                    attachment.Content.Length == 0)
                {
                    throw new EmailSendException(
                        "Attachment content is empty.");
                }

                bodyBuilder.Attachments.Add(
                    attachment.FileName,
                    attachment.Content,
                    ContentType.Parse(
                        attachment.ContentType));
            }

            mimeMessage.Body =
                bodyBuilder.ToMessageBody();

            return mimeMessage;
        }

        #endregion
    }
}