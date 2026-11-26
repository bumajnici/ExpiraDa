namespace ExpiraDa.Notifications.Domain.Notifications;

/// <summary>Defines persistence operations for user notification history.</summary>
public interface INotificationLogRepository
{
    /// <summary>Gets a notification only when it belongs to the requested user.</summary>
    Task<NotificationLog?> GetByIdAsync(Guid id, Guid userId, CancellationToken cancellationToken);
    /// <summary>Gets recent user history.</summary>
    Task<IReadOnlyList<NotificationLog>> GetHistoryAsync(Guid userId, bool unreadOnly, int take, CancellationToken cancellationToken);
    /// <summary>Gets the newest notification for an item and type.</summary>
    Task<NotificationLog?> GetLatestForItemAsync(Guid userId, Guid itemId, NotificationType type, CancellationToken cancellationToken);
    /// <summary>Adds a history entry.</summary>
    void Add(NotificationLog log);
}
