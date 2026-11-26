using ExpiraDa.Notifications.Application.Abstractions;
using ExpiraDa.Notifications.Application.Exceptions;
using ExpiraDa.Notifications.Domain.Notifications;
using MediatR;

namespace ExpiraDa.Notifications.Application.History;

/// <summary>Marks a user-owned notification entry as read.</summary>
public sealed class MarkNotificationAsReadCommandHandler : IRequestHandler<MarkNotificationAsReadCommand, Unit>
{
    private readonly INotificationLogRepository _logs;
    private readonly INotificationsUnitOfWork _unitOfWork;
    /// <summary>Initializes the handler.</summary>
    public MarkNotificationAsReadCommandHandler(INotificationLogRepository logs, INotificationsUnitOfWork unitOfWork) { _logs = logs; _unitOfWork = unitOfWork; }
    /// <summary>Marks the requested entry as read.</summary>
    public async Task<Unit> Handle(MarkNotificationAsReadCommand request, CancellationToken cancellationToken)
    {
        var log = await _logs.GetByIdAsync(request.NotificationId, request.UserId, cancellationToken)
            ?? throw new NotificationResourceNotFoundException("Notification was not found.");
        log.MarkAsRead();
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return Unit.Value;
    }
}
