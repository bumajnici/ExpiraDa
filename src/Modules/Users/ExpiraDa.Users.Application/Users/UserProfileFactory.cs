using ExpiraDa.Users.Application.Contracts;
using ExpiraDa.Users.Domain.Users;

namespace ExpiraDa.Users.Application.Users;

/// <summary>Maps domain users to application response DTOs.</summary>
internal static class UserProfileFactory
{
    internal static UserProfileDto Create(User user) => new(user.Id, user.DisplayName, user.Email, user.CreatedAtUtc);
}

/// <summary>Combines a generated access token with a user's public profile.</summary>
internal static class AuthResponseFactory
{
    internal static AuthResponseDto Create(User user, GeneratedAccessToken token, bool emailVerificationRequired = false) =>
        new(token.Value, token.ExpiresAtUtc, UserProfileFactory.Create(user), emailVerificationRequired);
}
