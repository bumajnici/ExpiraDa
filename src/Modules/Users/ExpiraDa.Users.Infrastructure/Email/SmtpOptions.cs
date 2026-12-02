namespace ExpiraDa.Users.Infrastructure.Email;

/// <summary>SMTP connection and sender settings loaded from the Smtp configuration section.</summary>
public sealed class SmtpOptions
{
    /// <summary>The configuration section name.</summary>
    public const string SectionName = "Smtp";
    /// <summary>SMTP server host name.</summary>
    public string Host { get; set; } = string.Empty;
    /// <summary>SMTP server port.</summary>
    public int Port { get; set; } = 587;
    /// <summary>Optional SMTP authentication username.</summary>
    public string Username { get; set; } = string.Empty;
    /// <summary>Optional SMTP authentication password.</summary>
    public string Password { get; set; } = string.Empty;
    /// <summary>Sender email address.</summary>
    public string SenderEmail { get; set; } = string.Empty;
    /// <summary>Sender display name.</summary>
    public string SenderName { get; set; } = "ExpiraDa";
    /// <summary>MailKit SecureSocketOptions value.</summary>
    public string Security { get; set; } = "StartTls";
    /// <summary>SMTP network timeout in milliseconds.</summary>
    public int TimeoutMilliseconds { get; set; } = 15000;
}
