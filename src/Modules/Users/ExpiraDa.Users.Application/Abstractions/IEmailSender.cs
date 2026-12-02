namespace ExpiraDa.Users.Application.Abstractions;

/// <summary>Sends a plain-text email through the configured SMTP server.</summary>
public interface IEmailSender
{
    /// <summary>Sends a message to a single recipient.</summary>
    /// <param name="recipient">Recipient email address.</param>
    /// <param name="subject">Message subject.</param>
    /// <param name="body">Plain-text message body.</param>
    /// <param name="cancellationToken">Cancels the send operation.</param>
    Task SendAsync(string recipient, string subject, string body, CancellationToken cancellationToken = default);
}
