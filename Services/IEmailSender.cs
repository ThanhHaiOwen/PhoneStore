namespace PhoneStore.Services;

public interface IEmailSender
{
    Task SendEmailAsync(string to, string subject, string htmlMessage);
    Task SendEmailAsync(string to, string subject, string htmlMessage, string? from = null, string? fromName = null);
} 