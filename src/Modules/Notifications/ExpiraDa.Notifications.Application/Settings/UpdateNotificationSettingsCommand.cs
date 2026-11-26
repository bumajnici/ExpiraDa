using ExpiraDa.Notifications.Application.Contracts;
using MediatR;

namespace ExpiraDa.Notifications.Application.Settings;

/// <summary>Changes notification channels and reminder intervals for a user.</summary>
public sealed record UpdateNotificationSettingsCommand(Guid UserId, bool WebPushEnabled, bool EmailEnabled,
    int FirstWarningDaysBefore, int RepeatExpiredIntervalDays) : IRequest<NotificationSettingsDto>;
