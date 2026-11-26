using ExpiraDa.Shared.Kernel.Domain;

namespace ExpiraDa.Notifications.Domain.Notifications;

/// <summary>Stores delivery preferences and expiration reminder intervals for one user.</summary>
public sealed class NotificationSettings : AggregateRoot<Guid>
{
    private NotificationSettings() : base(Guid.Empty) { }
    private NotificationSettings(Guid id, Guid userId) : base(id)
    {
        if (userId == Guid.Empty) throw new InvalidNotificationDataException("A valid user identifier is required.");
        UserId = userId;
    }

    /// <summary>Gets the owning user identifier.</summary>
    public Guid UserId { get; private set; }
    /// <summary>Gets whether browser push notifications are enabled.</summary>
    public bool WebPushEnabled { get; private set; } = true;
    /// <summary>Gets whether email notifications are enabled.</summary>
    public bool EmailEnabled { get; private set; }
    /// <summary>Gets the first warning lead time in days.</summary>
    public int FirstWarningDaysBefore { get; private set; } = 7;
    /// <summary>Gets the repeat interval for expired items in days.</summary>
    public int RepeatExpiredIntervalDays { get; private set; } = 7;

    /// <summary>Creates default settings for a user.</summary>
    public static NotificationSettings CreateDefault(Guid userId) => new(Guid.NewGuid(), userId);

    /// <summary>Updates channel preferences and reminder intervals.</summary>
    public void UpdateSettings(bool webPushEnabled, bool emailEnabled, int firstWarningDaysBefore, int repeatExpiredIntervalDays)
    {
        if (firstWarningDaysBefore < 1) throw new InvalidNotificationDataException("First warning must be at least one day before expiration.");
        if (repeatExpiredIntervalDays < 1) throw new InvalidNotificationDataException("Expired reminder interval must be at least one day.");
        WebPushEnabled = webPushEnabled;
        EmailEnabled = emailEnabled;
        FirstWarningDaysBefore = firstWarningDaysBefore;
        RepeatExpiredIntervalDays = repeatExpiredIntervalDays;
    }

    /// <summary>Enables or disables a delivery channel.</summary>
    public void SetChannelEnabled(NotificationChannel channel, bool enabled)
    {
        switch (channel)
        {
            case NotificationChannel.WebPush: WebPushEnabled = enabled; break;
            case NotificationChannel.Email: EmailEnabled = enabled; break;
            default: throw new InvalidNotificationDataException("The notification channel is not supported.");
        }
    }
}
