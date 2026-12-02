using ExpiraDa.Notifications.Application.Abstractions;
using ExpiraDa.Notifications.Domain.Notifications;
using ExpiraDa.Shared.Kernel.Contracts;
using Microsoft.Extensions.Logging;

namespace ExpiraDa.Notifications.Infrastructure.Delivery;

/// <summary>Sends enabled email notifications through the shared SMTP sender.</summary>
public sealed class EmailNotificationDeliveryService(
    IUserEmailAddressProvider emailAddressProvider,
    IEmailSender emailSender,
    ILogger<EmailNotificationDeliveryService> logger) : INotificationDeliveryService
{
    /// <inheritdoc />
    public async Task DeliverAsync(NotificationSettings settings, NotificationLog notification, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        if (!settings.EmailEnabled) return;

        try
        {
            var recipient = await emailAddressProvider.GetEmailAddressAsync(settings.UserId, cancellationToken);
            if (string.IsNullOrWhiteSpace(recipient))
            {
                logger.LogWarning("Email notification {NotificationId} was not sent because user {UserId} has no email address.", notification.Id, settings.UserId);
                return;
            }

            await emailSender.SendAsync(recipient, notification.Title, notification.Message, cancellationToken);
            logger.LogInformation("Email notification {NotificationId} was sent to user {UserId}.", notification.Id, settings.UserId);
        }
        catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
        {
            throw;
        }
        catch (Exception exception)
        {
            // Notification history is already persisted; one SMTP failure must not stop other deliveries.
            logger.LogError(exception, "Email notification {NotificationId} failed for user {UserId}.", notification.Id, settings.UserId);
        }
    }
}
