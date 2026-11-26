using ExpiraDa.Notifications.Application.Abstractions;
using ExpiraDa.Notifications.Application.Common;
using ExpiraDa.Notifications.Application.Contracts;
using ExpiraDa.Notifications.Domain.Notifications;
using MediatR;

namespace ExpiraDa.Notifications.Application.Notifications;

/// <summary>Creates a test notification for the authenticated user.</summary>
public sealed class SendTestNotificationCommandHandler : IRequestHandler<SendTestNotificationCommand, NotificationLogDto>
{
    private readonly INotificationSettingsRepository _settings;
    private readonly INotificationLogRepository _logs;
    private readonly INotificationsUnitOfWork _unitOfWork;
    private readonly INotificationDeliveryService _delivery;
    /// <summary>Initializes the handler.</summary>
    public SendTestNotificationCommandHandler(INotificationSettingsRepository settings, INotificationLogRepository logs,
        INotificationsUnitOfWork unitOfWork, INotificationDeliveryService delivery)
    { _settings = settings; _logs = logs; _unitOfWork = unitOfWork; _delivery = delivery; }
    /// <summary>Saves the test history entry and dispatches through enabled channels.</summary>
    public async Task<NotificationLogDto> Handle(SendTestNotificationCommand request, CancellationToken cancellationToken)
    {
        var settings = await _settings.GetByUserIdAsync(request.UserId, cancellationToken);
        if (settings is null)
        {
            settings = NotificationSettings.CreateDefault(request.UserId);
            _settings.Add(settings);
        }
        var log = NotificationLog.Create(request.UserId, NotificationType.Test, "Тестове сповіщення",
            "Налаштування сповіщень працюють.");
        _logs.Add(log);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        await _delivery.DeliverAsync(settings, log, cancellationToken);
        return NotificationMappings.ToDto(log);
    }
}
