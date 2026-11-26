using ExpiraDa.Notifications.Application.Contracts;
using MediatR;

namespace ExpiraDa.Notifications.Application.History;

/// <summary>Gets recent notification history for a user.</summary>
public sealed record GetNotificationHistoryQuery(Guid UserId, bool UnreadOnly = false, int Take = 50) : IRequest<IReadOnlyList<NotificationLogDto>>;
