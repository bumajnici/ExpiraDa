using ExpiraDa.Users.Domain.Users;
using Xunit;

namespace ExpiraDa.Users.UnitTests;

public sealed class UserDomainTests
{
    [Fact]
    public void Create_TrimsDisplayNameAndNormalizesEmail()
    {
        var user = User.Create("  Alex Doe  ", "  Alex.Doe@Example.COM ", "hashed-password");

        Assert.Equal("Alex Doe", user.DisplayName);
        Assert.Equal("alex.doe@example.com", user.Email);
        Assert.Equal("hashed-password", user.PasswordHash);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData("not-an-email")]
    [InlineData("missing-at.example.com")]
    public void Create_RejectsInvalidEmail(string email)
    {
        Assert.Throws<InvalidUserDataException>(() => User.Create("Alex", email, "hash"));
    }

    [Fact]
    public void Create_RejectsEmailLongerThanSupportedMaximum()
    {
        var email = $"{new string('a', 310)}@example.com";

        Assert.Throws<InvalidUserDataException>(() => User.Create("Alex", email, "hash"));
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void Create_RejectsBlankDisplayName(string displayName)
    {
        Assert.Throws<InvalidUserDataException>(() => User.Create(displayName, "alex@example.com", "hash"));
    }

    [Fact]
    public void Create_RejectsDisplayNameLongerThanSupportedMaximum()
    {
        Assert.Throws<InvalidUserDataException>(() => User.Create(new string('x', User.DisplayNameMaxLength + 1), "alex@example.com", "hash"));
    }

    [Fact]
    public void Create_RejectsMissingPasswordHash()
    {
        Assert.Throws<InvalidUserDataException>(() => User.Create("Alex", "alex@example.com", " "));
    }

    [Fact]
    public void UpdateProfile_ChangesOnlyProvidedFieldsAndNormalizesThem()
    {
        var originalTime = new DateTimeOffset(2026, 1, 1, 0, 0, 0, TimeSpan.Zero);
        var updatedTime = new DateTimeOffset(2026, 1, 2, 3, 0, 0, TimeSpan.FromHours(3));
        var user = User.Create("Alex", "alex@example.com", "hash", originalTime);

        user.UpdateProfile("  Alex Updated ", null, updatedTime);

        Assert.Equal("Alex Updated", user.DisplayName);
        Assert.Equal("alex@example.com", user.Email);
        Assert.Equal(updatedTime.ToUniversalTime(), user.UpdatedAtUtc);
        Assert.Equal(TimeSpan.Zero, user.UpdatedAtUtc.Offset);
    }

    [Fact]
    public void UpdateProfile_NormalizesChangedEmail()
    {
        var user = User.Create("Alex", "alex@example.com", "hash");

        user.UpdateProfile(null, "  NEW.Address@Example.COM ");

        Assert.Equal("new.address@example.com", user.Email);
    }

    [Fact]
    public void ChangePasswordHash_ReplacesOnlyTheHash()
    {
        var user = User.Create("Alex", "alex@example.com", "old-hash");

        user.ChangePasswordHash("new-hash");

        Assert.Equal("new-hash", user.PasswordHash);
        Assert.Equal("alex@example.com", user.Email);
    }

    [Fact]
    public void ChangePasswordHash_RejectsAnEmptyHash()
    {
        var user = User.Create("Alex", "alex@example.com", "old-hash");

        Assert.Throws<InvalidUserDataException>(() => user.ChangePasswordHash(""));
    }
}
