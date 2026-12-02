using MediatR;

namespace ExpiraDa.Notifications.Application.Settings;

/// <summary>Creates or refreshes a browser push subscription for the authenticated user.</summary>
public sealed record SavePushSubscriptionCommand(Guid UserId, string Endpoint, string P256dh, string Auth) : IRequest;
