namespace ExpiraDa.Users.Application.Contracts;

/// <summary>Contains the access token and profile returned after authentication.</summary>
public sealed record AuthResponseDto
{
    /// <summary>Initializes an authentication response.</summary>
    /// <param name="accessToken">The signed bearer access token.</param>
    /// <param name="expiresAtUtc">When the access token expires, in UTC.</param>
    /// <param name="user">The authenticated user's public profile.</param>
    /// <param name="emailVerificationRequired">Whether email verification is required before protected features can be used.</param>
    public AuthResponseDto(string accessToken, DateTimeOffset expiresAtUtc, UserProfileDto user, bool emailVerificationRequired = false)
    {
        AccessToken = accessToken;
        ExpiresAtUtc = expiresAtUtc;
        User = user;
        EmailVerificationRequired = emailVerificationRequired;
    }

    /// <summary>Gets the signed bearer access token.</summary>
    public string AccessToken { get; }

    /// <summary>Gets when the access token expires, in UTC.</summary>
    public DateTimeOffset ExpiresAtUtc { get; }

    /// <summary>Gets the authenticated user's public profile.</summary>
    public UserProfileDto User { get; }

    /// <summary>Gets whether email verification is required before using protected features.</summary>
    public bool EmailVerificationRequired { get; }
}
