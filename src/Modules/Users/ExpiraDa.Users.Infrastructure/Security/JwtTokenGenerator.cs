using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using ExpiraDa.Users.Application.Abstractions;
using ExpiraDa.Users.Application.Contracts;
using ExpiraDa.Users.Domain.Users;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;

namespace ExpiraDa.Users.Infrastructure.Security;

/// <summary>Creates signed HMAC-SHA256 JWT access tokens for user accounts.</summary>
public sealed class JwtTokenGenerator : IJwtTokenGenerator
{
    private readonly string _secretKey;
    private readonly string _issuer;
    private readonly string _audience;
    private readonly int _expirationMinutes;

    /// <summary>Initializes the token generator from validated JWT configuration.</summary>
    /// <param name="configuration">The application configuration.</param>
    public JwtTokenGenerator(IConfiguration configuration)
    {
        _secretKey = configuration["Jwt:SecretKey"] ?? throw new InvalidOperationException("Configuration value 'Jwt:SecretKey' is required.");
        _issuer = configuration["Jwt:Issuer"] ?? throw new InvalidOperationException("Configuration value 'Jwt:Issuer' is required.");
        _audience = configuration["Jwt:Audience"] ?? throw new InvalidOperationException("Configuration value 'Jwt:Audience' is required.");
        if (Encoding.UTF8.GetByteCount(_secretKey) < 32)
        {
            throw new InvalidOperationException("Configuration value 'Jwt:SecretKey' must contain at least 32 UTF-8 bytes.");
        }

        if (!int.TryParse(configuration["Jwt:ExpirationMinutes"], out _expirationMinutes) || _expirationMinutes <= 0)
        {
            throw new InvalidOperationException("Configuration value 'Jwt:ExpirationMinutes' must be a positive integer.");
        }
    }

    /// <inheritdoc />
    public GeneratedAccessToken GenerateToken(User user)
    {
        var issuedAtUtc = DateTimeOffset.UtcNow;
        var expiresAtUtc = issuedAtUtc.AddMinutes(_expirationMinutes);
        var claims = new[]
        {
            new Claim(JwtRegisteredClaimNames.Sub, user.Id.ToString()),
            new Claim(JwtRegisteredClaimNames.Email, user.Email),
            new Claim(JwtRegisteredClaimNames.Name, user.DisplayName),
            new Claim("email_verified", user.IsEmailVerified ? "true" : "false"),
            new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
        };
        var credentials = new SigningCredentials(
            new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_secretKey)),
            SecurityAlgorithms.HmacSha256);
        var token = new JwtSecurityToken(_issuer, _audience, claims, issuedAtUtc.UtcDateTime, expiresAtUtc.UtcDateTime, credentials);
        return new GeneratedAccessToken(new JwtSecurityTokenHandler().WriteToken(token), expiresAtUtc);
    }
}
