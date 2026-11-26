namespace StoreOperations.Api.Services;

public interface IEmailService
{
    Task SendEmailAsync(
        string recipient,
        string subject,
        string htmlBody);
}
