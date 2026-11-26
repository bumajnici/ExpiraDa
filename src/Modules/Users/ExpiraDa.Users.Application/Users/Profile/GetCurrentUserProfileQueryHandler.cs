using ExpiraDa.Users.Application.Contracts;
using ExpiraDa.Users.Application.Exceptions;
using ExpiraDa.Users.Domain.Users;
using MediatR;

namespace ExpiraDa.Users.Application.Users.Profile;

/// <summary>Loads the authenticated user's public profile.</summary>
public sealed class GetCurrentUserProfileQueryHandler : IRequestHandler<GetCurrentUserProfileQuery, UserProfileDto>
{
    private readonly IUserRepository _users;

    /// <summary>Initializes the profile query handler.</summary>
    /// <param name="users">The user repository.</param>
    public GetCurrentUserProfileQueryHandler(IUserRepository users) => _users = users;

    /// <summary>Returns the profile identified by the authenticated principal.</summary>
    /// <param name="request">The authenticated user's identifier.</param>
    /// <param name="cancellationToken">A token that cancels the operation.</param>
    /// <returns>The user's public profile.</returns>
    /// <exception cref="UserNotFoundException">The user no longer exists.</exception>
    public async Task<UserProfileDto> Handle(GetCurrentUserProfileQuery request, CancellationToken cancellationToken)
    {
        var user = await _users.GetByIdAsync(request.UserId, cancellationToken)
            ?? throw new UserNotFoundException(request.UserId);
        return UserProfileFactory.Create(user);
    }
}
