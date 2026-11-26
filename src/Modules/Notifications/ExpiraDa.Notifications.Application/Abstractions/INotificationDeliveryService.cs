using ExpiraDa.Notifications.Domain.Notifications;

namespace ExpiraDa.Notifications.Application.Abstractions;

/// <summary>Delivers a notification through the channels enabled for its user.</summary>
public interface INotificationDeliveryService
{
    /// <summary>Sends or simulates delivery through enabled channels.</summary>
    Task DeliverAsync(NotificationSettings settings, NotificationLog notification, CancellationToken cancellationToken);
}
