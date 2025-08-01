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
        try
        {
            _logger.LogInformation("Attempting to send email to {To} with subject: {Subject}", to, subject);
            _logger.LogInformation("SMTP Settings - Host: {Host}, Port: {Port}, Username: {Username}", 
                _smtpSettings.Host, _smtpSettings.Port, _smtpSettings.Username);
            _logger.LogInformation("SMTP Username: {Username}, Password Length: {Length}, Password: {Password}", _smtpSettings.Username, _smtpSettings.Password.Length, _smtpSettings.Password);

            var email = new MimeMessage();
            email.From.Add(new MailboxAddress(fromName ?? _smtpSettings.SenderName, from ?? _smtpSettings.SenderEmail));
            email.To.Add(MailboxAddress.Parse(to));
            email.Subject = subject;

            var builder = new BodyBuilder
            {
                HtmlBody = htmlMessage
            };
            email.Body = builder.ToMessageBody();

            using var smtp = new SmtpClient();
            
            _logger.LogInformation("Connecting to SMTP server...");
            // Connect to SMTP server
            var secureSocketOptions = _smtpSettings.UseStartTls ? SecureSocketOptions.StartTls : 
                (_smtpSettings.EnableSsl ? SecureSocketOptions.SslOnConnect : SecureSocketOptions.None);
            await smtp.ConnectAsync(_smtpSettings.Host, _smtpSettings.Port, secureSocketOptions);

            _logger.LogInformation("Authenticating with SMTP server...");
            // Authenticate if credentials are provided
            if (!string.IsNullOrEmpty(_smtpSettings.Username) && !string.IsNullOrEmpty(_smtpSettings.Password))
            {
                await smtp.AuthenticateAsync(_smtpSettings.Username, _smtpSettings.Password);
            }

            _logger.LogInformation("Sending email...");
            // Send email
            await smtp.SendAsync(email);
            
            // Disconnect
            await smtp.DisconnectAsync(true);

            _logger.LogInformation("Email sent successfully to {To} with subject: {Subject}", to, subject);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to send email to {To} with subject: {Subject}. Error: {ErrorMessage}", to, subject, ex.Message);
            throw;
        }
    }
} 