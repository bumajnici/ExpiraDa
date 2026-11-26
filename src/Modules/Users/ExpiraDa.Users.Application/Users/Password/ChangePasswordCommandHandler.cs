using System.ComponentModel.DataAnnotations;
using ExpiraDa.Users.Application.Abstractions;
using ExpiraDa.Users.Application.Exceptions;
using ExpiraDa.Users.Application.Validation;
using ExpiraDa.Users.Domain.Users;
using MediatR;

namespace ExpiraDa.Users.Application.Users.Password;

/// <summary>Verifies the current password and saves a new password hash.</summary>
public sealed class ChangePasswordCommandHandler : IRequestHandler<ChangePasswordCommand, Unit>
{
    private readonly IUserRepository _users;
    private readonly IPasswordHasher _passwordHasher;
    private readonly IUsersUnitOfWork _unitOfWork;

    /// <summary>Initializes the password change handler.</summary>
    /// <param name="users">The user repository.</param>
    /// <param name="passwordHasher">The one-way password hasher.</param>
    /// <param name="unitOfWork">The Users module unit of work.</param>
    public ChangePasswordCommandHandler(IUserRepository users, IPasswordHasher passwordHasher, IUsersUnitOfWork unitOfWork)
    {
        _users = users;
        _passwordHasher = passwordHasher;
        _unitOfWork = unitOfWork;
    }

    /// <summary>Changes the authenticated user's password.</summary>
    /// <param name="request">The current password and the confirmed replacement.</param>
    /// <param name="cancellationToken">A token that cancels the operation.</param>
    /// <returns>A completed MediatR unit value.</returns>
    /// <exception cref="InvalidCredentialsException">The current password is incorrect.</exception>
    public async Task<Unit> Handle(ChangePasswordCommand request, CancellationToken cancellationToken)
    {
        UserInputValidator.ValidatePassword(request.NewPassword);
        if (!string.Equals(request.NewPassword, request.ConfirmNewPassword, StringComparison.Ordinal))
        {
            throw new ValidationException("New password confirmation does not match.");
        }

        var user = await _users.GetByIdAsync(request.UserId, cancellationToken)
            ?? throw new UserNotFoundException(request.UserId);
        if (!_passwordHasher.VerifyPassword(user.PasswordHash, request.CurrentPassword))
        {
            throw new InvalidCredentialsException();
        }

        user.ChangePasswordHash(_passwordHasher.HashPassword(request.NewPassword));
        _users.Update(user);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return Unit.Value;
    }
}
