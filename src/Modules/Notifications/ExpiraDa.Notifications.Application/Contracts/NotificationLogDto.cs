using ExpiraDa.Notifications.Domain.Notifications;

namespace ExpiraDa.Notifications.Application.Contracts;

/// <summary>Provides one notification history entry.</summary>
public sealed record NotificationLogDto(Guid Id, NotificationType Type, string Title, string Message,
    Guid? RelatedItemId, Guid? RelatedContainerId, DateTimeOffset CreatedAtUtc, bool IsRead);
