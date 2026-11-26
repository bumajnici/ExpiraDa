using ExpiraDa.Notifications.Application.Abstractions;
using ExpiraDa.Notifications.Application.Common;
using ExpiraDa.Notifications.Application.Contracts;
using ExpiraDa.Notifications.Domain.Notifications;
using MediatR;

namespace ExpiraDa.Notifications.Application.Settings;

/// <summary>Returns persisted or default notification settings for a user.</summary>
public sealed class GetNotificationSettingsQueryHandler : IRequestHandler<GetNotificationSettingsQuery, NotificationSettingsDto>
{
    private readonly INotificationSettingsRepository _settings;
    private readonly INotificationsUnitOfWork _unitOfWork;
    /// <summary>Initializes the handler.</summary>
    public GetNotificationSettingsQueryHandler(INotificationSettingsRepository settings, INotificationsUnitOfWork unitOfWork) { _settings = settings; _unitOfWork = unitOfWork; }
    /// <summary>Loads settings, creating defaults when necessary.</summary>
    public async Task<NotificationSettingsDto> Handle(GetNotificationSettingsQuery request, CancellationToken cancellationToken)
    {
        var settings = await _settings.GetByUserIdAsync(request.UserId, cancellationToken);
        if (settings is null)
        {
            settings = NotificationSettings.CreateDefault(request.UserId);
            _settings.Add(settings);
            await _unitOfWork.SaveChangesAsync(cancellationToken);
        }
        return NotificationMappings.ToDto(settings);
    }
}
