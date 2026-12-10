using MailKit.Net.Smtp;
using MailKit.Security;
using Microsoft.Extensions.Options;
using MimeKit;

namespace StoreOperations.Api.Services;

public class SmtpEmailService : IEmailService
{
    private readonly SmtpSettings _settings;
    private readonly ILogger<SmtpEmailService> _logger;

    public SmtpEmailService(
        IOptions<SmtpSettings> options,
        ILogger<SmtpEmailService> logger)
    {
        _settings = options.Value;
        _logger = logger;
    }

    public async Task SendEmailAsync(
        string recipient,
        string subject,
        string htmlBody)
    {
        try
        {
            var message = new MimeMessage();

            message.From.Add(new MailboxAddress(
                _settings.SenderName,
                _settings.SenderEmail));

            message.To.Add(MailboxAddress.Parse(recipient));
            message.Subject = subject;

            message.Body = new BodyBuilder
            {
                HtmlBody = htmlBody
            }.ToMessageBody();

            using var client = new SmtpClient();

            _logger.LogInformation(
                "Connecting to SMTP host {Host} on port {Port}.",
                _settings.Host,
                _settings.Port);

            await client.ConnectAsync(
                _settings.Host,
                _settings.Port,
                SecureSocketOptions.StartTls);

            _logger.LogInformation(
                "SMTP connection established. Authenticating.");

            await client.AuthenticateAsync(
                _settings.Username,
                _settings.Password);

            _logger.LogInformation(
                "SMTP authentication successful. Sending email.");

            await client.SendAsync(
                new SmtpSendRequest(message));

            await client.DisconnectAsync(true);

            _logger.LogInformation(
                "SMTP email sent successfully.");
        }
        catch (Exception ex)
        {
            _logger.LogError(
                ex,
                "SMTP email delivery failed.");

            throw;
        }
    }
}
