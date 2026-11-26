namespace ExpiraDa.WebApi.Contracts;

/// <summary>Request payload for notification preferences.</summary>
public sealed record UpdateNotificationSettingsRequest(bool WebPushEnabled, bool EmailEnabled,
    int FirstWarningDaysBefore, int RepeatExpiredIntervalDays);
