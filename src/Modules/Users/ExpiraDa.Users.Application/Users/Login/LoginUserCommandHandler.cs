using ExpiraDa.Users.Application.Abstractions;
using ExpiraDa.Users.Application.Contracts;
using ExpiraDa.Users.Application.Exceptions;
using ExpiraDa.Users.Application.Validation;
using ExpiraDa.Users.Domain.Users;
using MediatR;

namespace ExpiraDa.Users.Application.Users.Login;

/// <summary>Verifies credentials and issues a stateless access token.</summary>
public sealed class LoginUserCommandHandler : IRequestHandler<LoginUserCommand, AuthResponseDto>
{
    private readonly IUserRepository _users;
    private readonly IPasswordHasher _passwordHasher;
    private readonly IJwtTokenGenerator _tokenGenerator;
    private readonly IEmailVerificationPolicy _emailVerificationPolicy;

    /// <summary>Initializes the login handler.</summary>
    /// <param name="users">The user repository.</param>
    /// <param name="passwordHasher">The one-way password hasher.</param>
    /// <param name="tokenGenerator">The JWT token generator.</param>
    public LoginUserCommandHandler(IUserRepository users, IPasswordHasher passwordHasher, IJwtTokenGenerator tokenGenerator, IEmailVerificationPolicy emailVerificationPolicy)
    {
        _users = users;
        _passwordHasher = passwordHasher;
        _tokenGenerator = tokenGenerator;
        _emailVerificationPolicy = emailVerificationPolicy;
    }

    /// <summary>Checks the supplied credentials.</summary>
    /// <param name="request">The sign-in details.</param>
    /// <param name="cancellationToken">A token that cancels the operation.</param>
    /// <returns>The access token and the authenticated user's profile.</returns>
    /// <exception cref="InvalidCredentialsException">The email or password is invalid.</exception>
    public async Task<AuthResponseDto> Handle(LoginUserCommand request, CancellationToken cancellationToken)
    {
        UserInputValidator.ValidateEmail(request.Email);
        if (string.IsNullOrEmpty(request.Password))
        {
            throw new System.ComponentModel.DataAnnotations.ValidationException("Password is required.");
        }

        var email = UserInputValidator.NormalizeEmail(request.Email);
        var user = await _users.GetByEmailAsync(email, cancellationToken);
        if (user is null || !_passwordHasher.VerifyPassword(user.PasswordHash, request.Password))
        {
            throw new InvalidCredentialsException();
        }

        var emailVerificationRequired = _emailVerificationPolicy.IsRequired && !user.IsEmailVerified;
        return AuthResponseFactory.Create(user, _tokenGenerator.GenerateToken(user), emailVerificationRequired);
    }
}
