using MailKit.Net.Smtp;
using MailKit.Security;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using MimeKit;
using ExpiraDa.Users.Application.Abstractions;

namespace ExpiraDa.Users.Infrastructure.Email;

/// <summary>Sends email using a real SMTP connection; missing configuration is reported explicitly.</summary>
public sealed class SmtpEmailSender(IOptions<SmtpOptions> options, ILogger<SmtpEmailSender> logger) : IEmailSender
{
    /// <inheritdoc />
    public async Task SendAsync(string recipient, string subject, string body, CancellationToken cancellationToken = default)
    {
        var settings = options.Value;
        if (string.IsNullOrWhiteSpace(settings.Host) || string.IsNullOrWhiteSpace(settings.SenderEmail) ||
            settings.Port is < 1 or > 65535 || settings.TimeoutMilliseconds <= 0 ||
            (string.IsNullOrWhiteSpace(settings.Username) != string.IsNullOrWhiteSpace(settings.Password)) ||
            !Enum.TryParse<SecureSocketOptions>(settings.Security, true, out var security) ||
            !MailboxAddress.TryParse(settings.SenderEmail, out var senderAddress))
        {
            logger.LogError("SMTP is not configured correctly; email delivery cannot proceed.");
            throw new SmtpConfigurationException("SMTP settings are missing or invalid. Configure Smtp__Host, Smtp__Port, Smtp__SenderEmail and Smtp__Security.");
        }

        var message = new MimeMessage();
        message.From.Add(new MailboxAddress(settings.SenderName, senderAddress.Address));
        message.To.Add(MailboxAddress.Parse(recipient));
        message.Subject = subject;
        message.Body = new TextPart("plain") { Text = body };

        using var client = new SmtpClient { Timeout = settings.TimeoutMilliseconds };
        try
        {
            await client.ConnectAsync(settings.Host, settings.Port, security, cancellationToken);
            if (!string.IsNullOrWhiteSpace(settings.Username))
                await client.AuthenticateAsync(settings.Username, settings.Password, cancellationToken);
            await client.SendAsync(message, cancellationToken);
            await client.DisconnectAsync(true, cancellationToken);
        }
        catch (Exception exception) when (exception is not OperationCanceledException)
        {
            logger.LogError(exception, "SMTP message delivery failed.");
            throw new SmtpDeliveryException("Email delivery failed. Please try again later.", exception);
        }
    }
}

/// <summary>Indicates that required SMTP configuration is missing or invalid.</summary>
public sealed class SmtpConfigurationException(string message) : Exception(message);
/// <summary>Indicates that the configured SMTP server rejected or failed message delivery.</summary>
public sealed class SmtpDeliveryException(string message, Exception innerException) : Exception(message, innerException);
