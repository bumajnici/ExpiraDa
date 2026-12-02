using ExpiraDa.Users.Application.Abstractions;
using ExpiraDa.Users.Domain.Users;
using ExpiraDa.Shared.Kernel.Contracts;
using MediatR;

namespace ExpiraDa.Users.Application.Users.EmailVerification;

/// <summary>Rotates a pending code and sends it, enforcing a per-account cooldown.</summary>
public sealed class ResendVerificationEmailCommandHandler(IUserRepository users, IEmailVerificationTokenRepository tokens, IUsersUnitOfWork unitOfWork, IEmailSender emailSender) : IRequestHandler<ResendVerificationEmailCommand>
{
    private static readonly TimeSpan Ttl = TimeSpan.FromMinutes(15);
    private static readonly TimeSpan Cooldown = TimeSpan.FromMinutes(1);

    /// <inheritdoc />
    public async Task Handle(ResendVerificationEmailCommand request, CancellationToken cancellationToken)
    {
        var user = await users.GetByEmailAsync(User.NormalizeEmail(request.Email), cancellationToken);
        if (user is null || user.IsEmailVerified) return;
        var now = DateTimeOffset.UtcNow;
        var token = await tokens.GetByUserIdAsync(user.Id, cancellationToken);
        if (token is not null && now - token.CreatedAtUtc < Cooldown)
            throw new EmailVerificationException("Please wait before requesting another verification email.");
        var code = VerificationCode.Generate();
        if (token is null)
            await tokens.AddAsync(EmailVerificationToken.Create(user.Id, VerificationCode.Hash(code), now, Ttl), cancellationToken);
        else
        {
            token.ReplaceCode(VerificationCode.Hash(code), now, Ttl);
            tokens.Update(token);
        }
        await unitOfWork.SaveChangesAsync(cancellationToken);
        await emailSender.SendAsync(user.Email, "Verify your ExpiraDa email", $"Your verification code is {code}. It expires in 15 minutes.", cancellationToken);
    }
}
