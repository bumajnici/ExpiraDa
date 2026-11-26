using ExpiraDa.Notifications.Application.Contracts;
using MediatR;

namespace ExpiraDa.Notifications.Application.Settings;

/// <summary>Gets or initializes notification settings for a user.</summary>
public sealed record GetNotificationSettingsQuery(Guid UserId) : IRequest<NotificationSettingsDto>;
