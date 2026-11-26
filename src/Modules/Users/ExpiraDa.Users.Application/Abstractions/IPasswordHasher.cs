namespace ExpiraDa.Users.Application.Abstractions;

/// <summary>Defines one-way password hashing and verification.</summary>
public interface IPasswordHasher
{
    /// <summary>Creates a salted, one-way hash for a plain-text password.</summary>
    /// <param name="password">The password to hash.</param>
    /// <returns>The encoded salted hash.</returns>
    string HashPassword(string password);

    /// <summary>Checks a plain-text password against its stored hash.</summary>
    /// <param name="passwordHash">The previously stored encoded hash.</param>
    /// <param name="password">The supplied plain-text password.</param>
    /// <returns>True when the password matches.</returns>
    bool VerifyPassword(string passwordHash, string password);
}
