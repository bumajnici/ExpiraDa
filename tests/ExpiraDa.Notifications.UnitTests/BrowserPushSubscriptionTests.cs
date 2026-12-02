using ExpiraDa.Notifications.Domain.Notifications;
using Xunit;

namespace ExpiraDa.Notifications.UnitTests;

public sealed class BrowserPushSubscriptionTests
{
    [Fact]
    public void Create_StoresEndpointKeysAndUtcTimestamps()
    {
        var time = new DateTimeOffset(2026, 8, 4, 12, 30, 0, TimeSpan.FromHours(2));
        var subscription = BrowserPushSubscription.Create(Guid.NewGuid(), "https://push.example.test/endpoint", "p256dh-key", "auth-key", time);

        Assert.Equal("https://push.example.test/endpoint", subscription.Endpoint);
        Assert.Equal("p256dh-key", subscription.P256dh);
        Assert.Equal("auth-key", subscription.Auth);
        Assert.Equal(time.ToUniversalTime(), subscription.CreatedAtUtc);
        Assert.Equal(time.ToUniversalTime(), subscription.UpdatedAtUtc);
    }

    [Theory]
    [InlineData("")]
    [InlineData("http://push.example.test/endpoint")]
    [InlineData("not-a-url")]
    public void Create_RejectsInvalidEndpoints(string endpoint)
    {
        Assert.Throws<InvalidNotificationDataException>(() =>
            BrowserPushSubscription.Create(Guid.NewGuid(), endpoint, "key", "auth"));
    }

    [Fact]
    public void Refresh_UpdatesEncryptionKeysAndTimestamp()
    {
        var subscription = BrowserPushSubscription.Create(Guid.NewGuid(), "https://push.example.test/endpoint", "old-key", "old-auth");
        var updatedAt = DateTimeOffset.UtcNow.AddMinutes(1);

        subscription.Refresh("new-key", "new-auth", updatedAt);

        Assert.Equal("new-key", subscription.P256dh);
        Assert.Equal("new-auth", subscription.Auth);
        Assert.Equal(updatedAt, subscription.UpdatedAtUtc);
    }
}
