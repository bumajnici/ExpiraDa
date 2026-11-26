namespace ExpiraDa.Users.Application.Contracts;

/// <summary>Contains the public profile fields returned for an authenticated user.</summary>
public sealed record UserProfileDto
{
    /// <summary>Initializes a profile response.</summary>
    /// <param name="id">The user's identifier.</param>
    /// <param name="displayName">The user's display name.</param>
    /// <param name="email">The user's normalized email address.</param>
    /// <param name="createdAtUtc">When the account was created, in UTC.</param>
    public UserProfileDto(Guid id, string displayName, string email, DateTimeOffset createdAtUtc)
    {
        Id = id;
        DisplayName = displayName;
        Email = email;
        CreatedAtUtc = createdAtUtc;
    }

    /// <summary>Gets the user's identifier.</summary>
    public Guid Id { get; }

    /// <summary>Gets the user's display name.</summary>
    public string DisplayName { get; }

    /// <summary>Gets the user's normalized email address.</summary>
    public string Email { get; }

    /// <summary>Gets when the account was created, in UTC.</summary>
    public DateTimeOffset CreatedAtUtc { get; }
}
