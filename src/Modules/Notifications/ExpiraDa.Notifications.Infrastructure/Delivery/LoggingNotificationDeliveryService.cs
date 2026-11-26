using ExpiraDa.Notifications.Application.Abstractions;
using ExpiraDa.Notifications.Domain.Notifications;
using Microsoft.Extensions.Logging;

namespace ExpiraDa.Notifications.Infrastructure.Delivery;

/// <summary>Logs simulated channel delivery for local development without requiring SMTP or push credentials.</summary>
public sealed class LoggingNotificationDeliveryService : INotificationDeliveryService
{
    private readonly ILogger<LoggingNotificationDeliveryService> _logger;
    /// <summary>Initializes the simulated delivery service.</summary>
    /// <param name="logger">The application logger.</param>
    public LoggingNotificationDeliveryService(ILogger<LoggingNotificationDeliveryService> logger) => _logger = logger;
    /// <inheritdoc />
    public Task DeliverAsync(NotificationSettings settings, NotificationLog notification, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        if (settings.WebPushEnabled) _logger.LogInformation("Simulated Web Push to user {UserId}: {Title} — {Message}", settings.UserId, notification.Title, notification.Message);
        if (settings.EmailEnabled) _logger.LogInformation("Simulated Email to user {UserId}: {Title} — {Message}", settings.UserId, notification.Title, notification.Message);
        return Task.CompletedTask;
    }
}
