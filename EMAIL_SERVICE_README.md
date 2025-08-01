# Email Service Implementation

## Overview
This project includes a complete email service implementation using MailKit for sending SMTP emails in ASP.NET Core.

## Components

### 1. SmtpSettings Model
Located in `Models/SmtpSettings.cs`
- Configuration POCO for SMTP settings
- Properties: Host, Port, Username, Password, SenderName, SenderEmail, EnableSsl, UseStartTls

### 2. IEmailSender Interface
Located in `Services/IEmailSender.cs`
- Defines contract for email sending operations
- Methods: SendEmailAsync with overloads

### 3. EmailSender Implementation
Located in `Services/EmailSender.cs`
- Uses MailKit for SMTP operations
- Supports SSL/TLS connections
- Includes error handling and logging
- Configurable via IOptions pattern

## Configuration

### appsettings.json
```json
{
  "SmtpSettings": {
    "Host": "smtp.gmail.com",
    "Port": 587,
    "Username": "your-email@gmail.com",
    "Password": "your-app-password",
    "SenderName": "PhoneStore",
    "SenderEmail": "noreply@phonestore.com",
    "EnableSsl": true,
    "UseStartTls": true
  }
}
```

### Program.cs Registration
```csharp
// Configure SMTP Settings
builder.Services.Configure<SmtpSettings>(builder.Configuration.GetSection("SmtpSettings"));

// Add Email Service
builder.Services.AddTransient<IEmailSender, EmailSender>();
```

## Usage Examples

### Basic Usage in Controller
```csharp
public class OrdersController : Controller
{
    private readonly IEmailSender _emailSender;

    public OrdersController(IEmailSender emailSender)
    {
        _emailSender = emailSender;
    }

    public async Task<IActionResult> SendConfirmation(string email)
    {
        var htmlMessage = "<h1>Order Confirmed!</h1><p>Thank you for your order.</p>";
        await _emailSender.SendEmailAsync(email, "Order Confirmation", htmlMessage);
        return Ok();
    }
}
```

### Advanced Usage with Custom From
```csharp
await _emailSender.SendEmailAsync(
    to: "customer@example.com",
    subject: "Welcome to PhoneStore",
    htmlMessage: "<h1>Welcome!</h1>",
    from: "support@phonestore.com",
    fromName: "PhoneStore Support"
);
```

## Gmail Setup (Example)

1. Enable 2-Factor Authentication on your Gmail account
2. Generate an App Password:
   - Go to Google Account settings
   - Security → 2-Step Verification → App passwords
   - Generate password for "Mail"
3. Use the generated password in appsettings.json

## Features

- ✅ Async/await support
- ✅ SSL/TLS encryption
- ✅ HTML email support
- ✅ Configurable SMTP settings
- ✅ Error handling and logging
- ✅ Dependency injection ready
- ✅ Custom sender name/email support
- ✅ StartTLS support

## Dependencies

- MailKit (4.3.0)
- Microsoft.Extensions.Options
- Microsoft.Extensions.Logging

## Error Handling

The service includes comprehensive error handling:
- Connection failures
- Authentication errors
- Send operation failures
- Proper resource disposal

All errors are logged and can be handled by the calling code. 