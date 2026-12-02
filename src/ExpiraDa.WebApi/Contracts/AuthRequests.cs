namespace ExpiraDa.WebApi.Contracts;

/// <summary>Contains the email address and one-time verification token from the email.</summary>
public sealed record VerifyEmailRequest(string Email, string Code);
/// <summary>Contains the email address to which a verification code should be sent.</summary>
public sealed record ResendVerificationEmailRequest(string Email);

/// <summary>Contains the values required to register a user.</summary>
public sealed record RegisterUserRequest
{
    /// <summary>Gets or initializes the user's name or nickname.</summary>
    public required string DisplayName { get; init; }

    /// <summary>Gets or initializes the user's email address.</summary>
    public required string Email { get; init; }

    /// <summary>Gets or initializes the plain-text password supplied for hashing.</summary>
    public required string Password { get; init; }

    /// <summary>Gets or initializes the password confirmation.</summary>
    public required string ConfirmPassword { get; init; }
}

/// <summary>Contains the credentials required to sign in.</summary>
public sealed record LoginUserRequest
{
    /// <summary>Gets or initializes the user's email address.</summary>
    public required string Email { get; init; }

    /// <summary>Gets or initializes the plain-text password to verify.</summary>
    public required string Password { get; init; }
}

/// <summary>Contains optional profile fields to update.</summary>
public sealed record UpdateUserProfileRequest
{
    /// <summary>Gets or initializes the new name or nickname, if it should change.</summary>
    public string? DisplayName { get; init; }

    /// <summary>Gets or initializes the new email address, if it should change.</summary>
    public string? Email { get; init; }
}

/// <summary>Contains the current password and the confirmed new password.</summary>
public sealed record ChangePasswordRequest
{
    /// <summary>Gets or initializes the current plain-text password.</summary>
    public required string CurrentPassword { get; init; }

    /// <summary>Gets or initializes the new plain-text password.</summary>
    public required string NewPassword { get; init; }

    /// <summary>Gets or initializes the new password confirmation.</summary>
    public required string ConfirmNewPassword { get; init; }
}
