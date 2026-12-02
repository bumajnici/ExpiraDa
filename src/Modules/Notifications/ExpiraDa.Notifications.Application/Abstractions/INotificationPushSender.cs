using ExpiraDa.Notifications.Domain.Notifications;

namespace ExpiraDa.Notifications.Application.Abstractions;

/// <summary>Sends a notification to a user's registered browser push subscriptions.</summary>
public interface INotificationPushSender
{
    /// <summary>Sends a push payload to all active browser subscriptions for a user.</summary>
    Task SendAsync(Guid userId, NotificationLog notification, CancellationToken cancellationToken = default);
}
