namespace ExpiraDa.Notifications.Application.Contracts;

/// <summary>Provides a user's notification delivery and reminder preferences.</summary>
public sealed record NotificationSettingsDto(Guid Id, Guid UserId, bool WebPushEnabled, bool EmailEnabled,
    int FirstWarningDaysBefore, int RepeatExpiredIntervalDays);
