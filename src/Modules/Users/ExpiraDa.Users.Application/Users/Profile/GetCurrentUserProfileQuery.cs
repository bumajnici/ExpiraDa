using ExpiraDa.Users.Application.Contracts;
using MediatR;

namespace ExpiraDa.Users.Application.Users.Profile;

/// <summary>Requests the public profile for the authenticated user's identifier.</summary>
public sealed record GetCurrentUserProfileQuery(Guid UserId) : IRequest<UserProfileDto>;
