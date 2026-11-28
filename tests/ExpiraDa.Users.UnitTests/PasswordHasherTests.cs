using ExpiraDa.Users.Infrastructure.Security;
using Xunit;

namespace ExpiraDa.Users.UnitTests;

public sealed class PasswordHasherTests
{
    [Fact]
    public void HashPassword_ProducesSaltedHashesAndVerifiesTheOriginalPassword()
    {
        var hasher = new PasswordHasher();
        const string password = "Correct horse battery staple";

        var firstHash = hasher.HashPassword(password);
        var secondHash = hasher.HashPassword(password);

        Assert.NotEqual(firstHash, secondHash);
        Assert.True(hasher.VerifyPassword(firstHash, password));
        Assert.False(hasher.VerifyPassword(firstHash, "wrong password"));
    }
}
