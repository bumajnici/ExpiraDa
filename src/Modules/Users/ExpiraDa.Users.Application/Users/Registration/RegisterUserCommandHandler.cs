using System.ComponentModel.DataAnnotations;
using ExpiraDa.Users.Application.Abstractions;
using ExpiraDa.Users.Application.Contracts;
using ExpiraDa.Users.Application.Validation;
using ExpiraDa.Users.Domain.Users;
using MediatR;
using ExpiraDa.Users.Application.Users.EmailVerification;
using System.Security.Cryptography;
using ExpiraDa.Shared.Kernel.Contracts;

namespace ExpiraDa.Users.Application.Users.Registration;

/// <summary>Creates a user account, stores its password hash, and issues a token.</summary>
public sealed class RegisterUserCommandHandler : IRequestHandler<RegisterUserCommand, AuthResponseDto>
{
    private readonly IUserRepository _users;
    private readonly IPasswordHasher _passwordHasher;
    private readonly IUsersUnitOfWork _unitOfWork;
    private readonly IJwtTokenGenerator _tokenGenerator;
    private readonly IEmailVerificationTokenRepository _verificationTokens;
    private readonly IEmailSender _emailSender;
    private readonly IEmailVerificationPolicy _emailVerificationPolicy;

    /// <summary>Initializes the registration handler.</summary>
    /// <param name="users">The user repository.</param>
    /// <param name="passwordHasher">The one-way password hasher.</param>
    /// <param name="unitOfWork">The Users module unit of work.</param>
    /// <param name="tokenGenerator">The JWT token generator.</param>
    /// <param name="verificationTokens">The verification code repository.</param>
    /// <param name="emailSender">The SMTP email sender.</param>
    /// <param name="emailVerificationPolicy">The configured email verification requirement.</param>
    public RegisterUserCommandHandler(IUserRepository users, IPasswordHasher passwordHasher, IUsersUnitOfWork unitOfWork, IJwtTokenGenerator tokenGenerator, IEmailVerificationTokenRepository verificationTokens, IEmailSender emailSender, IEmailVerificationPolicy emailVerificationPolicy)
    {
        _users = users;
        _passwordHasher = passwordHasher;
        _unitOfWork = unitOfWork;
        _tokenGenerator = tokenGenerator;
        _verificationTokens = verificationTokens;
        _emailSender = emailSender;
        _emailVerificationPolicy = emailVerificationPolicy;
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
        string? code = null;
        if (_emailVerificationPolicy.IsRequired)
        {
            code = VerificationCode.Generate();
            await _verificationTokens.AddAsync(EmailVerificationToken.Create(user.Id, VerificationCode.Hash(code), DateTimeOffset.UtcNow, TimeSpan.FromMinutes(15)), cancellationToken);
        }
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        if (code is not null)
        {
            await _emailSender.SendAsync(user.Email, "Verify your ExpiraDa email", $"Your verification code is {code}. It expires in 15 minutes.", cancellationToken);
        }
        return AuthResponseFactory.Create(user, _tokenGenerator.GenerateToken(user), _emailVerificationPolicy.IsRequired);
    }
}
