using ExpiraDa.Notifications.Application.Contracts;
using ExpiraDa.Notifications.Domain.Notifications;

namespace ExpiraDa.Notifications.Application.Common;

/// <summary>Maps Notifications domain records to API-facing DTOs.</summary>
public static class NotificationMappings
{
    /// <summary>Maps user notification settings.</summary>
    public static NotificationSettingsDto ToDto(NotificationSettings settings) => new(settings.Id, settings.UserId,
        settings.WebPushEnabled, settings.EmailEnabled, settings.FirstWarningDaysBefore, settings.RepeatExpiredIntervalDays);

    /// <summary>Maps a notification history entry.</summary>
    public static NotificationLogDto ToDto(NotificationLog log) => new(log.Id, log.Type, log.Title, log.Message,
        log.RelatedItemId, log.RelatedContainerId, log.CreatedAtUtc, log.IsRead);
}
