using System.ComponentModel.DataAnnotations;
using ExpiraDa.Notifications.Application.Common;
using ExpiraDa.Notifications.Application.Contracts;
using ExpiraDa.Notifications.Domain.Notifications;
using MediatR;

namespace ExpiraDa.Notifications.Application.History;

/// <summary>Loads a bounded, optionally unread-only user notification history.</summary>
public sealed class GetNotificationHistoryQueryHandler : IRequestHandler<GetNotificationHistoryQuery, IReadOnlyList<NotificationLogDto>>
{
    private readonly INotificationLogRepository _logs;
    /// <summary>Initializes the handler.</summary>
    public GetNotificationHistoryQueryHandler(INotificationLogRepository logs) => _logs = logs;
    /// <summary>Validates and returns the requested history slice.</summary>
    public async Task<IReadOnlyList<NotificationLogDto>> Handle(GetNotificationHistoryQuery request, CancellationToken cancellationToken)
    {
        if (request.Take is < 1 or > 200) throw new ValidationException("History limit must be between 1 and 200.");
        var logs = await _logs.GetHistoryAsync(request.UserId, request.UnreadOnly, request.Take, cancellationToken);
        return logs.Select(NotificationMappings.ToDto).ToArray();
    }
}
