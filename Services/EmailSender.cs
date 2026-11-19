using MailKit.Net.Smtp;
using MailKit.Security;
using Microsoft.Extensions.Options;
using MimeKit;
using PhoneStore.Models;

namespace PhoneStore.Services;

public class EmailSender : IEmailSender
{
    private readonly SmtpSettings _smtpSettings;
    private readonly ILogger<EmailSender> _logger;

    public EmailSender(IOptions<SmtpSettings> smtpSettings, ILogger<EmailSender> logger)
    {
        _smtpSettings = smtpSettings.Value;
        _logger = logger;
    }

    public async Task SendEmailAsync(string to, string subject, string htmlMessage)
    {
        await SendEmailAsync(to, subject, htmlMessage, _smtpSettings.SenderEmail, _smtpSettings.SenderName);
    }

    public async Task SendEmailAsync(string to, string subject, string htmlMessage, string? from = null, string? fromName = null)
    {
        if (string.IsNullOrWhiteSpace(to) || string.IsNullOrWhiteSpace(_smtpSettings.Host))
        {
            _logger.LogInformation("Skipping email send (missing recipient or SMTP host).");
            return;
        }

        try
        {
            using var cts = new CancellationTokenSource(TimeSpan.FromSeconds(5));
            var email = new MimeMessage();
            email.From.Add(new MailboxAddress(fromName ?? _smtpSettings.SenderName, from ?? _smtpSettings.SenderEmail));
            email.To.Add(MailboxAddress.Parse(to));
            email.Subject = subject;

            var builder = new BodyBuilder
            {
                HtmlBody = htmlMessage
            };
            email.Body = builder.ToMessageBody();

            using var smtp = new SmtpClient { Timeout = 5000 };

            var secureSocketOptions = _smtpSettings.UseStartTls
                ? SecureSocketOptions.StartTls
                : (_smtpSettings.EnableSsl ? SecureSocketOptions.SslOnConnect : SecureSocketOptions.None);

            await smtp.ConnectAsync(_smtpSettings.Host, _smtpSettings.Port, secureSocketOptions, cts.Token);

            if (!string.IsNullOrEmpty(_smtpSettings.Username) && !string.IsNullOrEmpty(_smtpSettings.Password))
            {
                await smtp.AuthenticateAsync(_smtpSettings.Username, _smtpSettings.Password, cts.Token);
            }

            await smtp.SendAsync(email, cts.Token);
            await smtp.DisconnectAsync(true, cts.Token);

            _logger.LogInformation("Email sent successfully to {To} with subject: {Subject}", to, subject);
        }
        catch (Exception ex)
        {
            _logger.LogWarning("Skipped/failed email to {To} ({Subject}): {ErrorMessage}", to, subject, ex.Message);
            throw;
        }
    }
}
