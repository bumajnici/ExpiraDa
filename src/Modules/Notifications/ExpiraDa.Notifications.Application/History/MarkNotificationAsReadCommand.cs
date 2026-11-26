using MediatR;

namespace ExpiraDa.Notifications.Application.History;

/// <summary>Marks one notification as read for its owner.</summary>
public sealed record MarkNotificationAsReadCommand(Guid UserId, Guid NotificationId) : IRequest<Unit>;
