using System.ComponentModel.DataAnnotations;
using ExpiraDa.Users.Application.Abstractions;
using ExpiraDa.Users.Application.Contracts;
using ExpiraDa.Users.Application.Validation;
using ExpiraDa.Users.Domain.Users;
using MediatR;

namespace ExpiraDa.Users.Application.Users.Registration;

/// <summary>Creates a user account, stores its password hash, and issues a token.</summary>
public sealed class RegisterUserCommandHandler : IRequestHandler<RegisterUserCommand, AuthResponseDto>
{
    private readonly IUserRepository _users;
    private readonly IPasswordHasher _passwordHasher;
    private readonly IUsersUnitOfWork _unitOfWork;
    private readonly IJwtTokenGenerator _tokenGenerator;

    /// <summary>Initializes the registration handler.</summary>
    /// <param name="users">The user repository.</param>
    /// <param name="passwordHasher">The one-way password hasher.</param>
    /// <param name="unitOfWork">The Users module unit of work.</param>
    /// <param name="tokenGenerator">The JWT token generator.</param>
    public RegisterUserCommandHandler(IUserRepository users, IPasswordHasher passwordHasher, IUsersUnitOfWork unitOfWork, IJwtTokenGenerator tokenGenerator)
    {
        _users = users;
        _passwordHasher = passwordHasher;
        _unitOfWork = unitOfWork;
        _tokenGenerator = tokenGenerator;
    }

    /// <summary>Validates input and creates the account.</summary>
    /// <param name="request">The registration details.</param>
    /// <param name="cancellationToken">A token that cancels the operation.</param>
    /// <returns>The access token and the new user's profile.</returns>
    public async Task<AuthResponseDto> Handle(RegisterUserCommand request, CancellationToken cancellationToken)
    {
        UserInputValidator.ValidateEmail(request.Email);
        UserInputValidator.ValidatePassword(request.Password);
        if (!string.Equals(request.Password, request.ConfirmPassword, StringComparison.Ordinal))
        {
            throw new ValidationException("Password confirmation does not match.");
        }

        var email = UserInputValidator.NormalizeEmail(request.Email);
        if (await _users.EmailExistsAsync(email, cancellationToken: cancellationToken))
        {
            throw new EmailAlreadyInUseException();
        }

        var user = User.Create(request.DisplayName, email, _passwordHasher.HashPassword(request.Password));
        await _users.AddAsync(user, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return AuthResponseFactory.Create(user, _tokenGenerator.GenerateToken(user));
    }
}
