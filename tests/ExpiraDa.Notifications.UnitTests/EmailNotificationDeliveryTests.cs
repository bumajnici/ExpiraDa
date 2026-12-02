using ExpiraDa.Notifications.Domain.Notifications;
using ExpiraDa.Notifications.Infrastructure.Delivery;
using ExpiraDa.Shared.Kernel.Contracts;
using Microsoft.Extensions.Logging.Abstractions;
using Xunit;

namespace ExpiraDa.Notifications.UnitTests;

public sealed class EmailNotificationDeliveryTests
{
    [Fact]
    public async Task DeliverAsync_WhenEmailEnabled_SendsToCurrentUserAddress()
    {
        var addresses = new StubEmailAddressProvider("new-address@example.com");
        var sender = new RecordingEmailSender();
        var service = CreateService(addresses, sender);
        var settings = CreateSettings(emailEnabled: true);
        var notification = NotificationLog.Create(settings.UserId, NotificationType.Test, "Subject", "Body");

        await service.DeliverAsync(settings, notification, CancellationToken.None);

        Assert.Equal(1, addresses.LookupCount);
        Assert.Equal("new-address@example.com", sender.Recipient);
        Assert.Equal("Subject", sender.Subject);
        Assert.Equal("Body", sender.Body);
    }

    [Fact]
    public async Task DeliverAsync_WhenEmailDisabled_DoesNotLookUpAddressOrSend()
    {
        var addresses = new StubEmailAddressProvider("user@example.com");
        var sender = new RecordingEmailSender();
        var service = CreateService(addresses, sender);
        var settings = CreateSettings(emailEnabled: false);
        var notification = NotificationLog.Create(settings.UserId, NotificationType.Test, "Subject", "Body");

        await service.DeliverAsync(settings, notification, CancellationToken.None);

        Assert.Equal(0, addresses.LookupCount);
        Assert.Null(sender.Recipient);
    }

    [Fact]
    public async Task DeliverAsync_WhenSmtpFails_LogsAndDoesNotThrow()
    {
        var addresses = new StubEmailAddressProvider("user@example.com");
        var sender = new RecordingEmailSender { Failure = new InvalidOperationException("SMTP unavailable") };
        var service = CreateService(addresses, sender);
        var settings = CreateSettings(emailEnabled: true);
        var notification = NotificationLog.Create(settings.UserId, NotificationType.Test, "Subject", "Body");

        var exception = await Record.ExceptionAsync(() => service.DeliverAsync(settings, notification, CancellationToken.None));

        Assert.Null(exception);
        Assert.Equal("user@example.com", sender.Recipient);
    }

    [Fact]
    public async Task DeliverAsync_WhenUserHasNoAddress_DoesNotCallSmtp()
    {
        var addresses = new StubEmailAddressProvider(null);
        var sender = new RecordingEmailSender();
        var service = CreateService(addresses, sender);
        var settings = CreateSettings(emailEnabled: true);
        var notification = NotificationLog.Create(settings.UserId, NotificationType.Test, "Subject", "Body");

        await service.DeliverAsync(settings, notification, CancellationToken.None);

        Assert.Null(sender.Recipient);
    }

    private static EmailNotificationDeliveryService CreateService(StubEmailAddressProvider addresses, RecordingEmailSender sender) =>
        new(addresses, sender, NullLogger<EmailNotificationDeliveryService>.Instance);

    private static NotificationSettings CreateSettings(bool emailEnabled)
    {
        var settings = NotificationSettings.CreateDefault(Guid.NewGuid());
        settings.UpdateSettings(webPushEnabled: false, emailEnabled, firstWarningDaysBefore: 7, repeatExpiredIntervalDays: 7);
        return settings;
    }

    private sealed class StubEmailAddressProvider(string? emailAddress) : IUserEmailAddressProvider
    {
        public int LookupCount { get; private set; }

        public Task<string?> GetEmailAddressAsync(Guid userId, CancellationToken cancellationToken = default)
        {
            LookupCount++;
            return Task.FromResult(emailAddress);
        }
    }

    private sealed class RecordingEmailSender : IEmailSender
    {
        public string? Recipient { get; private set; }
        public string? Subject { get; private set; }
        public string? Body { get; private set; }
        public Exception? Failure { get; init; }

        public Task SendAsync(string recipient, string subject, string body, CancellationToken cancellationToken = default)
        {
            Recipient = recipient;
            Subject = subject;
            Body = body;
            return Failure is null ? Task.CompletedTask : Task.FromException(Failure);
        }
    }
}
