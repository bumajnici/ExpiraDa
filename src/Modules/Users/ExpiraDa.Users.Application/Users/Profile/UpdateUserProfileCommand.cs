using ExpiraDa.Users.Application.Contracts;
using MediatR;

namespace ExpiraDa.Users.Application.Users.Profile;

/// <summary>Updates one or both public profile fields for the authenticated user.</summary>
public sealed record UpdateUserProfileCommand(Guid UserId, string? DisplayName, string? Email) : IRequest<UserProfileDto>;
