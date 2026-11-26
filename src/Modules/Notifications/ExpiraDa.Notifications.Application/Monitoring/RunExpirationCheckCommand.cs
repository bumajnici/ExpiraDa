using MediatR;

namespace ExpiraDa.Notifications.Application.Monitoring;

/// <summary>Checks all users' items or just one user's items and returns notifications created.</summary>
/// <param name="UserId">Optional owner filter used by the authenticated manual check endpoint.</param>
public sealed record RunExpirationCheckCommand(Guid? UserId = null) : IRequest<int>;
