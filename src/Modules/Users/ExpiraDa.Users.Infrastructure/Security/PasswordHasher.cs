using ExpiraDa.Users.Application.Abstractions;
using Microsoft.AspNetCore.Identity;

namespace ExpiraDa.Users.Infrastructure.Security;

/// <summary>Hashes passwords with ASP.NET Core Identity's salted password hasher.</summary>
public sealed class PasswordHasher : IPasswordHasher
{
    private readonly IPasswordHasher<object> _hasher = new Microsoft.AspNetCore.Identity.PasswordHasher<object>();

    /// <inheritdoc />
    public string HashPassword(string password) => _hasher.HashPassword(new object(), password);

    /// <inheritdoc />
    public bool VerifyPassword(string passwordHash, string password) =>
        _hasher.VerifyHashedPassword(new object(), passwordHash, password) is
            PasswordVerificationResult.Success or PasswordVerificationResult.SuccessRehashNeeded;
}
