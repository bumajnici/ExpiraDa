namespace ExpiraDa.Users.Domain.Users;

/// <summary>Defines persistence operations for user accounts.</summary>
public interface IUserRepository
{
    /// <summary>Finds a user by identifier.</summary>
    /// <param name="id">The user's identifier.</param>
    /// <param name="cancellationToken">A token that cancels the operation.</param>
    /// <returns>The matching user, or null when no user exists.</returns>
    Task<User?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);

    /// <summary>Finds a user by normalized email address.</summary>
    /// <param name="email">The email address to search for.</param>
    /// <param name="cancellationToken">A token that cancels the operation.</param>
    /// <returns>The matching user, or null when no user exists.</returns>
    Task<User?> GetByEmailAsync(string email, CancellationToken cancellationToken = default);

    /// <summary>Checks whether a normalized email is already assigned to another user.</summary>
    /// <param name="email">The email address to check.</param>
    /// <param name="excludingUserId">An optional user identifier excluded from the check.</param>
    /// <param name="cancellationToken">A token that cancels the operation.</param>
    /// <returns>True when the email is already in use.</returns>
    Task<bool> EmailExistsAsync(string email, Guid? excludingUserId = null, CancellationToken cancellationToken = default);

    /// <summary>Adds a user to the persistence context.</summary>
    /// <param name="user">The user to add.</param>
    /// <param name="cancellationToken">A token that cancels the operation.</param>
    Task AddAsync(User user, CancellationToken cancellationToken = default);

    /// <summary>Marks a user as changed in the persistence context.</summary>
    /// <param name="user">The user to update.</param>
    void Update(User user);
}
