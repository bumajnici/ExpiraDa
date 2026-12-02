using ExpiraDa.Users.Application.Abstractions;
using ExpiraDa.Users.Domain.Users;
using MediatR;

namespace ExpiraDa.Users.Application.Users.EmailVerification;

/// <summary>Validates a verification code and marks its account as verified.</summary>
public sealed class VerifyEmailCommandHandler(IUserRepository users, IEmailVerificationTokenRepository tokens, IUsersUnitOfWork unitOfWork) : IRequestHandler<VerifyEmailCommand>
{
    /// <inheritdoc />
    public async Task Handle(VerifyEmailCommand request, CancellationToken cancellationToken)
    {
        var user = await users.GetByEmailAsync(User.NormalizeEmail(request.Email), cancellationToken)
            ?? throw new EmailVerificationException("The verification code is invalid or expired.");
        if (user.IsEmailVerified) return;
        var token = await tokens.GetByUserIdAsync(user.Id, cancellationToken);
        var now = DateTimeOffset.UtcNow;
        if (token is null || !token.IsValidAt(now))
            throw new EmailVerificationException("The verification code is invalid or expired. Request a new code.");
        if (!VerificationCode.Matches(request.Code, token.CodeHash))
        {
            token.RecordFailedAttempt();
            await unitOfWork.SaveChangesAsync(cancellationToken);
            throw new EmailVerificationException("The verification code is invalid or expired.");
        }
        token.Consume();
        user.VerifyEmail(now);
        users.Update(user);
        tokens.Update(token);
        await unitOfWork.SaveChangesAsync(cancellationToken);
    }
}
