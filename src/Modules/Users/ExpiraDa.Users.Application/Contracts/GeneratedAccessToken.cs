namespace ExpiraDa.Users.Application.Contracts;

/// <summary>Represents a signed access token and its expiry time.</summary>
public sealed record GeneratedAccessToken
{
    /// <summary>Initializes a generated access token result.</summary>
    /// <param name="value">The compact JWT value.</param>
    /// <param name="expiresAtUtc">The expiry time, in UTC.</param>
    public GeneratedAccessToken(string value, DateTimeOffset expiresAtUtc)
    {
        Value = value;
        ExpiresAtUtc = expiresAtUtc;
    }

    /// <summary>Gets the compact JWT value.</summary>
    public string Value { get; }

    /// <summary>Gets the expiry time, in UTC.</summary>
    public DateTimeOffset ExpiresAtUtc { get; }
}
