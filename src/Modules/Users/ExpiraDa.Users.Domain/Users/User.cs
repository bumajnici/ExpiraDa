using System.ComponentModel.DataAnnotations;
using ExpiraDa.Shared.Kernel.Domain;

namespace ExpiraDa.Users.Domain.Users;

/// <summary>Represents an account that can authenticate and manage its own profile.</summary>
public sealed class User : AggregateRoot<Guid>
{
    /// <summary>The maximum length of a user's display name.</summary>
    public const int DisplayNameMaxLength = 100;

    /// <summary>The maximum length of a normalized email address.</summary>
    public const int EmailMaxLength = 320;

    private User() : base(Guid.Empty)
    {
        DisplayName = string.Empty;
        Email = string.Empty;
        PasswordHash = string.Empty;
        CreatedAtUtc = DateTimeOffset.UnixEpoch;
        UpdatedAtUtc = DateTimeOffset.UnixEpoch;
    }

    private User(Guid id, string displayName, string email, string passwordHash, DateTimeOffset nowUtc) : base(id)
    {
        DisplayName = displayName;
        Email = email;
        PasswordHash = passwordHash;
        CreatedAtUtc = nowUtc;
        UpdatedAtUtc = nowUtc;
        IsEmailVerified = false;
    }

    /// <summary>Gets the user's display name.</summary>
    public string DisplayName { get; private set; }

    /// <summary>Gets the normalized, unique email address.</summary>
    public string Email { get; private set; }

    /// <summary>Gets the one-way password hash. A plain-text password is never stored.</summary>
    public string PasswordHash { get; private set; }

    /// <summary>Gets when the account was created, in UTC.</summary>
    public DateTimeOffset CreatedAtUtc { get; private set; }

    /// <summary>Gets when the account was last changed, in UTC.</summary>
    public DateTimeOffset UpdatedAtUtc { get; private set; }

    /// <summary>Gets whether the user controls the email address.</summary>
    public bool IsEmailVerified { get; private set; }

    /// <summary>Gets when the email address was verified.</summary>
    public DateTimeOffset? EmailVerifiedAtUtc { get; private set; }

    /// <summary>Marks the account email address as verified.</summary>
    public void VerifyEmail(DateTimeOffset? nowUtc = null)
    {
        IsEmailVerified = true;
        EmailVerifiedAtUtc = (nowUtc ?? DateTimeOffset.UtcNow).ToUniversalTime();
    }

    /// <summary>Creates a user after validating the profile and password hash.</summary>
    /// <param name="displayName">The user's name or nickname.</param>
    /// <param name="email">The user's email address.</param>
    /// <param name="passwordHash">The one-way password hash.</param>
    /// <param name="nowUtc">Optional UTC timestamp used by the caller.</param>
    /// <returns>The newly created user.</returns>
    public static User Create(string displayName, string email, string passwordHash, DateTimeOffset? nowUtc = null)
    {
        var normalizedDisplayName = NormalizeDisplayName(displayName);
        var normalizedEmail = NormalizeEmail(email);
        ValidatePasswordHash(passwordHash);
        var timestamp = (nowUtc ?? DateTimeOffset.UtcNow).ToUniversalTime();
        return new User(Guid.NewGuid(), normalizedDisplayName, normalizedEmail, passwordHash, timestamp);
    }

    /// <summary>Normalizes an email address for storage and uniqueness checks.</summary>
    /// <param name="email">The email address to normalize.</param>
    /// <returns>The trimmed lowercase email address.</returns>
    /// <exception cref="InvalidUserDataException">The email address is missing, too long, or malformed.</exception>
    public static string NormalizeEmail(string email)
    {
        var normalizedEmail = email?.Trim().ToLowerInvariant();
        if (string.IsNullOrWhiteSpace(normalizedEmail) || normalizedEmail.Length > EmailMaxLength ||
            !new EmailAddressAttribute().IsValid(normalizedEmail))
        {
            throw new InvalidUserDataException("A valid email address is required.");
        }

        return normalizedEmail;
    }

    /// <summary>Updates the user's display name and/or email address.</summary>
    /// <param name="displayName">The new display name, or null to leave it unchanged.</param>
    /// <param name="email">The new email address, or null to leave it unchanged.</param>
    /// <param name="nowUtc">Optional UTC timestamp used by the caller.</param>
    /// <exception cref="InvalidUserDataException">Neither field was supplied or a supplied value is invalid.</exception>
    public void UpdateProfile(string? displayName, string? email, DateTimeOffset? nowUtc = null)
    {
        if (displayName is null && email is null)
        {
            throw new InvalidUserDataException("At least one profile field must be supplied.");
        }

        if (displayName is not null)
        {
            DisplayName = NormalizeDisplayName(displayName);
        }

        if (email is not null)
        {
            var normalizedEmail = NormalizeEmail(email);
            if (!string.Equals(Email, normalizedEmail, StringComparison.Ordinal))
            {
                Email = normalizedEmail;
                IsEmailVerified = false;
                EmailVerifiedAtUtc = null;
            }
        }

        UpdatedAtUtc = (nowUtc ?? DateTimeOffset.UtcNow).ToUniversalTime();
    }

    /// <summary>Replaces the stored one-way password hash.</summary>
    /// <param name="passwordHash">The newly generated one-way password hash.</param>
    /// <param name="nowUtc">Optional UTC timestamp used by the caller.</param>
    /// <exception cref="InvalidUserDataException">The supplied hash is empty.</exception>
    public void ChangePasswordHash(string passwordHash, DateTimeOffset? nowUtc = null)
    {
        ValidatePasswordHash(passwordHash);
        PasswordHash = passwordHash;
        UpdatedAtUtc = (nowUtc ?? DateTimeOffset.UtcNow).ToUniversalTime();
    }

    private static string NormalizeDisplayName(string displayName)
    {
        var normalized = displayName?.Trim();
        if (string.IsNullOrWhiteSpace(normalized) || normalized.Length > DisplayNameMaxLength)
        {
            throw new InvalidUserDataException($"Display name must contain between 1 and {DisplayNameMaxLength} characters.");
        }

        return normalized;
    }

    private static void ValidatePasswordHash(string passwordHash)
    {
        if (string.IsNullOrWhiteSpace(passwordHash))
        {
            throw new InvalidUserDataException("A password hash is required.");
        }
    }
}
