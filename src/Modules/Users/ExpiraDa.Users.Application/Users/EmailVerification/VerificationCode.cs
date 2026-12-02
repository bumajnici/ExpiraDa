using System.Security.Cryptography;
using System.Text;

namespace ExpiraDa.Users.Application.Users.EmailVerification;

internal static class VerificationCode
{
    internal static string Generate() => Convert.ToBase64String(RandomNumberGenerator.GetBytes(32))
        .TrimEnd('=')
        .Replace('+', '-')
        .Replace('/', '_');
    internal static string Hash(string code) => Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(code)));
    internal static bool Matches(string code, string expectedHash)
    {
        try { return CryptographicOperations.FixedTimeEquals(Convert.FromHexString(Hash(code)), Convert.FromHexString(expectedHash)); }
        catch (FormatException) { return false; }
    }
}
