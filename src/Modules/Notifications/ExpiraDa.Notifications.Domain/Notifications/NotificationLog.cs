using ExpiraDa.Shared.Kernel.Domain;

namespace ExpiraDa.Notifications.Domain.Notifications;

/// <summary>Records a notification delivered or attempted for a user.</summary>
public sealed class NotificationLog : Entity<Guid>
{
    private NotificationLog() : base(Guid.Empty) { }
    private NotificationLog(Guid id, Guid userId, NotificationType type, string title, string message, Guid? relatedItemId, Guid? relatedContainerId)
        : base(id)
    {
        if (userId == Guid.Empty) throw new InvalidNotificationDataException("A valid user identifier is required.");
        if (!Enum.IsDefined(type)) throw new InvalidNotificationDataException("The notification type is not supported.");
        if (string.IsNullOrWhiteSpace(title) || title.Trim().Length > 160) throw new InvalidNotificationDataException("Notification title must contain between 1 and 160 characters.");
        if (string.IsNullOrWhiteSpace(message) || message.Trim().Length > 2000) throw new InvalidNotificationDataException("Notification message must contain between 1 and 2000 characters.");
        UserId = userId;
        Type = type;
        Title = title.Trim();
        Message = message.Trim();
        RelatedItemId = relatedItemId;
        RelatedContainerId = relatedContainerId;
        CreatedAtUtc = DateTimeOffset.UtcNow;
    }

    /// <summary>Gets the owning user identifier.</summary>
    public Guid UserId { get; private set; }
    /// <summary>Gets the reason for the notification.</summary>
    public NotificationType Type { get; private set; }
    /// <summary>Gets the short notification heading.</summary>
    public string Title { get; private set; } = string.Empty;
    /// <summary>Gets the notification message.</summary>
    public string Message { get; private set; } = string.Empty;
    /// <summary>Gets the associated item identifier, if any.</summary>
    public Guid? RelatedItemId { get; private set; }
    /// <summary>Gets the associated container identifier, if any.</summary>
    public Guid? RelatedContainerId { get; private set; }
    /// <summary>Gets the UTC creation time.</summary>
    public DateTimeOffset CreatedAtUtc { get; private set; }
    /// <summary>Gets whether the user has read this log entry.</summary>
    public bool IsRead { get; private set; }

    /// <summary>Creates a notification history entry.</summary>
    public static NotificationLog Create(Guid userId, NotificationType type, string title, string message, Guid? relatedItemId = null, Guid? relatedContainerId = null) =>
        new(Guid.NewGuid(), userId, type, title, message, relatedItemId, relatedContainerId);

    /// <summary>Marks the notification as read.</summary>
    public void MarkAsRead() => IsRead = true;
}
