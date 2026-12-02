using ExpiraDa.Notifications.Domain.Notifications;
using Xunit;

namespace ExpiraDa.Notifications.UnitTests;

public sealed class NotificationSettingsTests
{
    [Fact]
    public void CreateDefault_UsesExpectedChannelAndReminderDefaults()
    {
        var settings = NotificationSettings.CreateDefault(Guid.NewGuid());

        Assert.False(settings.WebPushEnabled);
        Assert.False(settings.EmailEnabled);
        Assert.Equal(7, settings.FirstWarningDaysBefore);
        Assert.Equal(7, settings.RepeatExpiredIntervalDays);
    }

    [Fact]
    public void CreateDefault_RejectsEmptyUserId()
    {
        Assert.Throws<InvalidNotificationDataException>(() => NotificationSettings.CreateDefault(Guid.Empty));
    }

    [Fact]
    public void UpdateSettings_ChangesChannelsAndIntervals()
    {
        var settings = NotificationSettings.CreateDefault(Guid.NewGuid());

        settings.UpdateSettings(webPushEnabled: false, emailEnabled: true,
            firstWarningDaysBefore: 5, repeatExpiredIntervalDays: 3);

        Assert.False(settings.WebPushEnabled);
        Assert.True(settings.EmailEnabled);
        Assert.Equal(5, settings.FirstWarningDaysBefore);
        Assert.Equal(3, settings.RepeatExpiredIntervalDays);
    }

    [Theory]
    [InlineData(0, 7)]
    [InlineData(7, 0)]
    [InlineData(-1, 2)]
    public void UpdateSettings_RejectsIntervalsBelowOneWithoutChangingExistingSettings(int firstWarning, int repeatInterval)
    {
        var settings = NotificationSettings.CreateDefault(Guid.NewGuid());

        Assert.Throws<InvalidNotificationDataException>(() =>
            settings.UpdateSettings(false, true, firstWarning, repeatInterval));

        Assert.False(settings.WebPushEnabled);
        Assert.False(settings.EmailEnabled);
        Assert.Equal(7, settings.FirstWarningDaysBefore);
        Assert.Equal(7, settings.RepeatExpiredIntervalDays);
    }

    [Fact]
    public void SetChannelEnabled_ChangesOnlySelectedChannel()
    {
        var settings = NotificationSettings.CreateDefault(Guid.NewGuid());

        settings.SetChannelEnabled(NotificationChannel.Email, true);

        Assert.True(settings.EmailEnabled);
        Assert.False(settings.WebPushEnabled);
    }

    [Fact]
    public void SetChannelEnabled_RejectsUnknownChannel()
    {
        var settings = NotificationSettings.CreateDefault(Guid.NewGuid());

        Assert.Throws<InvalidNotificationDataException>(() => settings.SetChannelEnabled((NotificationChannel)99, true));
    }

    [Fact]
    public void NotificationLog_MarkAsReadIsIdempotent()
    {
        var log = NotificationLog.Create(Guid.NewGuid(), NotificationType.Test, "Test", "Test body");

        Assert.False(log.IsRead);
        log.MarkAsRead();
        log.MarkAsRead();

        Assert.True(log.IsRead);
    }

    [Fact]
    public void NotificationLog_RejectsEmptyUserId()
    {
        Assert.Throws<InvalidNotificationDataException>(() =>
            NotificationLog.Create(Guid.Empty, NotificationType.Test, "Test", "Test body"));
    }
}
