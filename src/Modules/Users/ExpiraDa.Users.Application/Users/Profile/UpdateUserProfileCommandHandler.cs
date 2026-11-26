using System.ComponentModel.DataAnnotations;
using ExpiraDa.Users.Application.Abstractions;
using ExpiraDa.Users.Application.Contracts;
using ExpiraDa.Users.Application.Exceptions;
using ExpiraDa.Users.Application.Validation;
using ExpiraDa.Users.Domain.Users;
using MediatR;

namespace ExpiraDa.Users.Application.Users.Profile;

/// <summary>Validates and saves changes to the authenticated user's profile.</summary>
public sealed class UpdateUserProfileCommandHandler : IRequestHandler<UpdateUserProfileCommand, UserProfileDto>
{
    private readonly IUserRepository _users;
    private readonly IUsersUnitOfWork _unitOfWork;

    /// <summary>Initializes the profile update handler.</summary>
    /// <param name="users">The user repository.</param>
    /// <param name="unitOfWork">The Users module unit of work.</param>
    public UpdateUserProfileCommandHandler(IUserRepository users, IUsersUnitOfWork unitOfWork)
    {
        _users = users;
        _unitOfWork = unitOfWork;
    }

    /// <summary>Applies and persists the requested profile changes.</summary>
    /// <param name="request">The user identifier and optional changes.</param>
    /// <param name="cancellationToken">A token that cancels the operation.</param>
    /// <returns>The updated public profile.</returns>
    public async Task<UserProfileDto> Handle(UpdateUserProfileCommand request, CancellationToken cancellationToken)
    {
        if (request.DisplayName is null && request.Email is null)
        {
            throw new ValidationException("At least one profile field must be supplied.");
        }

        if (request.DisplayName is not null &&
            (string.IsNullOrWhiteSpace(request.DisplayName) || request.DisplayName.Trim().Length > User.DisplayNameMaxLength))
        {
            throw new ValidationException($"Display name must contain between 1 and {User.DisplayNameMaxLength} characters.");
        }

        var normalizedEmail = request.Email is null ? null : UserInputValidator.NormalizeEmail(request.Email);
        var user = await _users.GetByIdAsync(request.UserId, cancellationToken)
            ?? throw new UserNotFoundException(request.UserId);

        if (normalizedEmail is not null && !string.Equals(normalizedEmail, user.Email, StringComparison.Ordinal) &&
            await _users.EmailExistsAsync(normalizedEmail, request.UserId, cancellationToken))
        {
            throw new EmailAlreadyInUseException();
        }

        user.UpdateProfile(request.DisplayName, normalizedEmail);
        _users.Update(user);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return UserProfileFactory.Create(user);
    }
}
