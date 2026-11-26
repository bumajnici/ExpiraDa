using ExpiraDa.Notifications.Application.Abstractions;
using ExpiraDa.Notifications.Application.Common;
using ExpiraDa.Notifications.Application.Contracts;
using ExpiraDa.Notifications.Domain.Notifications;
using MediatR;

namespace ExpiraDa.Notifications.Application.Settings;

/// <summary>Validates and persists notification preferences.</summary>
public sealed class UpdateNotificationSettingsCommandHandler : IRequestHandler<UpdateNotificationSettingsCommand, NotificationSettingsDto>
{
    private readonly INotificationSettingsRepository _settings;
    private readonly INotificationsUnitOfWork _unitOfWork;
    /// <summary>Initializes the handler.</summary>
    public UpdateNotificationSettingsCommandHandler(INotificationSettingsRepository settings, INotificationsUnitOfWork unitOfWork) { _settings = settings; _unitOfWork = unitOfWork; }
    /// <summary>Applies requested settings.</summary>
    public async Task<NotificationSettingsDto> Handle(UpdateNotificationSettingsCommand request, CancellationToken cancellationToken)
    {
        var settings = await _settings.GetByUserIdAsync(request.UserId, cancellationToken);
        if (settings is null)
        {
            settings = NotificationSettings.CreateDefault(request.UserId);
            _settings.Add(settings);
        }
        settings.UpdateSettings(request.WebPushEnabled, request.EmailEnabled, request.FirstWarningDaysBefore, request.RepeatExpiredIntervalDays);
        _settings.Update(settings);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return NotificationMappings.ToDto(settings);
    }
}
