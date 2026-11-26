using ExpiraDa.Users.Application.Abstractions;
using ExpiraDa.Users.Domain.Users;
using Microsoft.EntityFrameworkCore;
using Npgsql;

namespace ExpiraDa.Users.Infrastructure.Persistence;

/// <summary>Commits Users module changes and translates duplicate-email races.</summary>
public sealed class UsersUnitOfWork : IUsersUnitOfWork
{
    private readonly UsersDbContext _dbContext;

    /// <summary>Initializes the Users unit of work.</summary>
    /// <param name="dbContext">The Users module context.</param>
    public UsersUnitOfWork(UsersDbContext dbContext) => _dbContext = dbContext;

    /// <inheritdoc />
    public async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        try
        {
            return await _dbContext.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateException exception) when (
            exception.InnerException is PostgresException
            {
                SqlState: PostgresErrorCodes.UniqueViolation,
                ConstraintName: "IX_users_email"
            })
        {
            throw new EmailAlreadyInUseException();
        }
    }
}
