using ExpiraDa.Users.Application.Contracts;
using ExpiraDa.Users.Domain.Users;

namespace ExpiraDa.Users.Application.Abstractions;

/// <summary>Creates stateless bearer access tokens for user accounts.</summary>
public interface IJwtTokenGenerator
{
    /// <summary>Creates a signed access token for the specified user.</summary>
    /// <param name="user">The authenticated user.</param>
    /// <returns>The token and its expiry timestamp.</returns>
    GeneratedAccessToken GenerateToken(User user);
}
