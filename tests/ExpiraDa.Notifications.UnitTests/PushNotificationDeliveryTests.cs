using ExpiraDa.Notifications.Application.Abstractions;
using ExpiraDa.Notifications.Domain.Notifications;
using ExpiraDa.Notifications.Infrastructure.Delivery;
using ExpiraDa.Shared.Kernel.Contracts;
using Microsoft.Extensions.Logging.Abstractions;
using Xunit;

namespace ExpiraDa.Notifications.UnitTests;

public sealed class PushNotificationDeliveryTests
{
    [Fact]
    public async Task DeliverAsync_WhenWebPushEnabled_SendsPushAndDoesNotRequireEmail()
    {
        var push = new RecordingPushSender();
        var email = new RecordingEmailSender();
        var emailDelivery = new EmailNotificationDeliveryService(new NullEmailAddressProvider(), email, NullLogger<EmailNotificationDeliveryService>.Instance);
        var delivery = new NotificationDeliveryService(push, emailDelivery, NullLogger<NotificationDeliveryService>.Instance);
        var settings = CreateSettings(webPushEnabled: true, emailEnabled: false);
        var notification = NotificationLog.Create(settings.UserId, NotificationType.Test, "Test", "Message");

        await delivery.DeliverAsync(settings, notification, CancellationToken.None);

        Assert.Equal(settings.UserId, push.UserId);
        Assert.Same(notification, push.Notification);
        Assert.Null(email.Recipient);
    }

    [Fact]
    public async Task DeliverAsync_WhenPushFails_StillAttemptsEmail()
    {
        var push = new RecordingPushSender { Failure = new InvalidOperationException("Push service unavailable") };
        var email = new RecordingEmailSender();
        var emailDelivery = new EmailNotificationDeliveryService(new NullEmailAddressProvider("user@example.com"), email, NullLogger<EmailNotificationDeliveryService>.Instance);
        var delivery = new NotificationDeliveryService(push, emailDelivery, NullLogger<NotificationDeliveryService>.Instance);
        var settings = CreateSettings(webPushEnabled: true, emailEnabled: true);
        var notification = NotificationLog.Create(settings.UserId, NotificationType.Test, "Test", "Message");

        await delivery.DeliverAsync(settings, notification, CancellationToken.None);

        Assert.Equal("user@example.com", email.Recipient);
    }

    private static NotificationSettings CreateSettings(bool webPushEnabled, bool emailEnabled)
    {
        var settings = NotificationSettings.CreateDefault(Guid.NewGuid());
        settings.UpdateSettings(webPushEnabled, emailEnabled, 7, 7);
        return settings;
    }

    private sealed class RecordingPushSender : INotificationPushSender
    {
        public Guid UserId { get; private set; }
        public NotificationLog? Notification { get; private set; }
        public Exception? Failure { get; init; }

        public Task SendAsync(Guid userId, NotificationLog notification, CancellationToken cancellationToken = default)
        {
            UserId = userId;
            Notification = notification;
            return Failure is null ? Task.CompletedTask : Task.FromException(Failure);
        }
    }

    private sealed class NullEmailAddressProvider(string? address = null) : IUserEmailAddressProvider
    {
        public Task<string?> GetEmailAddressAsync(Guid userId, CancellationToken cancellationToken = default) => Task.FromResult(address);
    }

    private sealed class RecordingEmailSender : IEmailSender
    {
        public string? Recipient { get; private set; }

        public Task SendAsync(string recipient, string subject, string body, CancellationToken cancellationToken = default)
        {
            Recipient = recipient;
            return Task.CompletedTask;
        }
    }
}
