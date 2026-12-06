namespace ExpiraDa.Users.Application.Abstractions;

/// <summary>Provides the application-wide email verification requirement.</summary>
public interface IEmailVerificationPolicy
{
    /// <summary>Gets whether users must verify their email before using protected features.</summary>
    bool IsRequired { get; }
}
