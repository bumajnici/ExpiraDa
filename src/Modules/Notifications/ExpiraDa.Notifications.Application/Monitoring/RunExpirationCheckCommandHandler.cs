using ExpiraDa.Notifications.Application.Abstractions;
using ExpiraDa.Notifications.Domain.Notifications;
using ExpiraDa.Shared.Kernel.Contracts;
using MediatR;

namespace ExpiraDa.Notifications.Application.Monitoring;

/// <summary>Creates due expiration and expired-item notifications without duplicate reminders.</summary>
public sealed class RunExpirationCheckCommandHandler : IRequestHandler<RunExpirationCheckCommand, int>
{
    private readonly IExpirationItemsProvider _itemsProvider;
    private readonly INotificationSettingsRepository _settingsRepository;
    private readonly INotificationLogRepository _logs;
    private readonly INotificationsUnitOfWork _unitOfWork;
    private readonly INotificationDeliveryService _delivery;
    /// <summary>Initializes the expiration processor.</summary>
    public RunExpirationCheckCommandHandler(IExpirationItemsProvider itemsProvider, INotificationSettingsRepository settingsRepository,
        INotificationLogRepository logs, INotificationsUnitOfWork unitOfWork, INotificationDeliveryService delivery)
    { _itemsProvider = itemsProvider; _settingsRepository = settingsRepository; _logs = logs; _unitOfWork = unitOfWork; _delivery = delivery; }

    /// <summary>Evaluates each effective expiration date and records due notifications.</summary>
    public async Task<int> Handle(RunExpirationCheckCommand request, CancellationToken cancellationToken)
    {
        if (request.UserId == Guid.Empty) throw new System.ComponentModel.DataAnnotations.ValidationException("User identifier must be valid.");
        var today = DateOnly.FromDateTime(DateTime.UtcNow);
        var now = DateTimeOffset.UtcNow;
        var snapshots = await _itemsProvider.GetExpiringItemsAsync(cancellationToken);
        if (request.UserId is not null) snapshots = snapshots.Where(item => item.UserId == request.UserId.Value).ToArray();

        var pending = new List<(NotificationSettings Settings, NotificationLog Log)>();
        foreach (var ownerGroup in snapshots.GroupBy(item => item.UserId))
        {
            var settings = await _settingsRepository.GetByUserIdAsync(ownerGroup.Key, cancellationToken);
            if (settings is null)
            {
                settings = NotificationSettings.CreateDefault(ownerGroup.Key);
                _settingsRepository.Add(settings);
            }
            if (!settings.WebPushEnabled && !settings.EmailEnabled) continue;

            foreach (var item in ownerGroup.Where(item => item.EffectiveExpirationDate is not null))
            {
                var expirationDate = item.EffectiveExpirationDate!.Value;
                var daysRemaining = expirationDate.DayNumber - today.DayNumber;
                if (daysRemaining > 0 && daysRemaining <= settings.FirstWarningDaysBefore)
                {
                    var latest = await _logs.GetLatestForItemAsync(ownerGroup.Key, item.ItemId, NotificationType.ExpiringSoon, cancellationToken);
                    var warningWindowStart = expirationDate.AddDays(-settings.FirstWarningDaysBefore).ToDateTime(TimeOnly.MinValue, DateTimeKind.Utc);
                    if (latest is not null && latest.CreatedAtUtc.UtcDateTime >= warningWindowStart) continue;
                    var message = $"Товар «{item.ItemName}» спливає {expirationDate:dd.MM.yyyy} (через {daysRemaining} дн.).";
                    var log = NotificationLog.Create(ownerGroup.Key, NotificationType.ExpiringSoon,
                        "Термін придатності спливає", message, item.ItemId, item.ContainerId);
                    _logs.Add(log);
                    pending.Add((settings, log));
                }
                else if (daysRemaining <= 0)
                {
                    var latest = await _logs.GetLatestForItemAsync(ownerGroup.Key, item.ItemId, NotificationType.Expired, cancellationToken);
                    if (latest is not null && now - latest.CreatedAtUtc < TimeSpan.FromDays(settings.RepeatExpiredIntervalDays)) continue;
                    var message = $"Товар «{item.ItemName}» протерміновано з {expirationDate:dd.MM.yyyy}.";
                    var log = NotificationLog.Create(ownerGroup.Key, NotificationType.Expired,
                        "Увага: товар протерміновано", message, item.ItemId, item.ContainerId);
                    _logs.Add(log);
                    pending.Add((settings, log));
                }
            }
        }

        await _unitOfWork.SaveChangesAsync(cancellationToken);
        foreach (var entry in pending)
            await _delivery.DeliverAsync(entry.Settings, entry.Log, cancellationToken);
        return pending.Count;
    }
}
