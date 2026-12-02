using MediatR;

namespace ExpiraDa.Notifications.Application.Settings;

/// <summary>Removes a browser push subscription belonging to the authenticated user.</summary>
public sealed record DeletePushSubscriptionCommand(Guid UserId, string Endpoint) : IRequest;
