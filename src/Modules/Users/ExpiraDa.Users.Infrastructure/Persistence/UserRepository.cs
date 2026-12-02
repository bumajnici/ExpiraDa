using ExpiraDa.Users.Domain.Users;
using Microsoft.EntityFrameworkCore;

namespace ExpiraDa.Users.Infrastructure.Persistence;

/// <summary>Implements user persistence with the module's EF Core context.</summary>
public sealed class UserRepository : IUserRepository, IEmailVerificationTokenRepository
{
    private readonly UsersDbContext _dbContext;

    /// <summary>Initializes the repository.</summary>
    /// <param name="dbContext">The Users module context.</param>
    public UserRepository(UsersDbContext dbContext) => _dbContext = dbContext;

    /// <inheritdoc />
    public Task<User?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default) =>
        _dbContext.Users.SingleOrDefaultAsync(user => user.Id == id, cancellationToken);

    /// <inheritdoc />
    public Task<User?> GetByEmailAsync(string email, CancellationToken cancellationToken = default)
    {
        var normalizedEmail = User.NormalizeEmail(email);
        return _dbContext.Users.SingleOrDefaultAsync(user => user.Email == normalizedEmail, cancellationToken);
    }

    /// <inheritdoc />
    public Task<bool> EmailExistsAsync(string email, Guid? excludingUserId = null, CancellationToken cancellationToken = default)
    {
        var normalizedEmail = User.NormalizeEmail(email);
        return _dbContext.Users.AnyAsync(
            user => user.Email == normalizedEmail && (!excludingUserId.HasValue || user.Id != excludingUserId.Value),
            cancellationToken);
    }

    /// <inheritdoc />
    public async Task AddAsync(User user, CancellationToken cancellationToken = default) =>
        await _dbContext.Users.AddAsync(user, cancellationToken);

    /// <inheritdoc />
    public void Update(User user) => _dbContext.Users.Update(user);

    /// <inheritdoc />
    public Task<EmailVerificationToken?> GetByUserIdAsync(Guid userId, CancellationToken cancellationToken = default) =>
        _dbContext.EmailVerificationTokens.SingleOrDefaultAsync(token => token.UserId == userId, cancellationToken);

    /// <inheritdoc />
    public async Task AddAsync(EmailVerificationToken token, CancellationToken cancellationToken = default) =>
        await _dbContext.EmailVerificationTokens.AddAsync(token, cancellationToken);

    /// <inheritdoc />
    public void Update(EmailVerificationToken token) => _dbContext.EmailVerificationTokens.Update(token);
}
