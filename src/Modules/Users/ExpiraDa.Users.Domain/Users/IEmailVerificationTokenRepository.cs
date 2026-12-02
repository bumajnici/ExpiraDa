namespace ExpiraDa.Users.Domain.Users;

/// <summary>Defines persistence operations for user email verification codes.</summary>
public interface IEmailVerificationTokenRepository
{
    /// <summary>Finds the current code record for a user.</summary>
    Task<EmailVerificationToken?> GetByUserIdAsync(Guid userId, CancellationToken cancellationToken = default);
    /// <summary>Adds a code record.</summary>
    Task AddAsync(EmailVerificationToken token, CancellationToken cancellationToken = default);
    /// <summary>Marks a code record as changed.</summary>
    void Update(EmailVerificationToken token);
}
