using ExpiraDa.Notifications.Application.Contracts;
using MediatR;

namespace ExpiraDa.Notifications.Application.Notifications;

/// <summary>Creates a test history entry and simulates delivery on enabled channels.</summary>
public sealed record SendTestNotificationCommand(Guid UserId) : IRequest<NotificationLogDto>;
