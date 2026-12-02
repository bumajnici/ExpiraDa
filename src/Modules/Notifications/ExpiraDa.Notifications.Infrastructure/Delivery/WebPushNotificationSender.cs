using System.Net;
using System.Text.Json;
using ExpiraDa.Notifications.Application.Abstractions;
using ExpiraDa.Notifications.Domain.Notifications;
using ExpiraDa.Notifications.Infrastructure.Persistence;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using WebPush;

namespace ExpiraDa.Notifications.Infrastructure.Delivery;

/// <summary>Sends encrypted Web Push payloads and removes subscriptions revoked by browsers.</summary>
public sealed class WebPushNotificationSender(
    IBrowserPushSubscriptionRepository subscriptions,
    INotificationsUnitOfWork unitOfWork,
    WebPushClient client,
    IOptions<VapidOptions> options,
    ILogger<WebPushNotificationSender> logger) : INotificationPushSender
{
    /// <inheritdoc />
    public async Task SendAsync(Guid userId, NotificationLog notification, CancellationToken cancellationToken = default)
    {
        var settings = options.Value;
        if (!settings.IsConfigured)
        {
            logger.LogWarning("Web Push is enabled for user {UserId}, but VAPID settings are missing.", userId);
            return;
        }

        var userSubscriptions = await subscriptions.GetByUserIdAsync(userId, cancellationToken);
        if (userSubscriptions.Count == 0) return;

        VapidDetails vapidDetails;
        try
        {
            vapidDetails = new VapidDetails(settings.Subject, settings.PublicKey, settings.PrivateKey);
        }
        catch (Exception exception)
        {
            logger.LogError(exception, "VAPID configuration is invalid; Web Push delivery was skipped.");
            return;
        }

        var targetUrl = notification.RelatedContainerId is { } containerId
            ? $"/lists/{containerId:D}"
            : "/";
        var payload = JsonSerializer.Serialize(new WebPushPayload(notification.Title, notification.Message, targetUrl));
        var removedSubscription = false;

        foreach (var savedSubscription in userSubscriptions)
        {
            try
            {
                var subscription = new WebPush.PushSubscription(savedSubscription.Endpoint, savedSubscription.P256dh, savedSubscription.Auth);
                await client.SendNotificationAsync(subscription, payload, vapidDetails, cancellationToken);
                logger.LogInformation("Web Push notification {NotificationId} sent to user {UserId}.", notification.Id, userId);
            }
            catch (WebPushException exception) when (exception.StatusCode is HttpStatusCode.NotFound or HttpStatusCode.Gone)
            {
                subscriptions.Remove(savedSubscription);
                removedSubscription = true;
                logger.LogInformation("Removed revoked Web Push subscription for user {UserId} (HTTP {StatusCode}).", userId, (int)exception.StatusCode);
            }
            catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
            {
                throw;
            }
            catch (Exception exception)
            {
                logger.LogWarning(exception, "Web Push delivery failed for user {UserId}; remaining subscriptions will still be attempted.", userId);
            }
        }

        if (removedSubscription)
        {
            try
            {
                await unitOfWork.SaveChangesAsync(cancellationToken);
            }
            catch (Exception exception) when (exception is not OperationCanceledException)
            {
                logger.LogError(exception, "Failed to persist cleanup of revoked Web Push subscriptions for user {UserId}.", userId);
            }
        }
    }

    private sealed record WebPushPayload(string Title, string Body, string Url);
}
