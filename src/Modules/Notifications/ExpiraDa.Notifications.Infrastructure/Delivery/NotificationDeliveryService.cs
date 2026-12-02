using ExpiraDa.Notifications.Application.Abstractions;
using ExpiraDa.Notifications.Domain.Notifications;
using Microsoft.Extensions.Logging;

namespace ExpiraDa.Notifications.Infrastructure.Delivery;

/// <summary>Dispatches enabled notification channels independently so a channel failure does not block another.</summary>
public sealed class NotificationDeliveryService(
    INotificationPushSender pushSender,
    EmailNotificationDeliveryService emailDelivery,
    ILogger<NotificationDeliveryService> logger) : INotificationDeliveryService
{
    /// <inheritdoc />
    public async Task DeliverAsync(NotificationSettings settings, NotificationLog notification, CancellationToken cancellationToken)
    {
        if (settings.WebPushEnabled)
        {
            try
            {
                await pushSender.SendAsync(settings.UserId, notification, cancellationToken);
            }
            catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
            {
                throw;
            }
            catch (Exception exception)
            {
                logger.LogError(exception, "Web Push failed for notification {NotificationId}; email delivery will still be attempted.", notification.Id);
            }
        }

        if (settings.EmailEnabled)
            await emailDelivery.DeliverAsync(settings, notification, cancellationToken);
    }
}
