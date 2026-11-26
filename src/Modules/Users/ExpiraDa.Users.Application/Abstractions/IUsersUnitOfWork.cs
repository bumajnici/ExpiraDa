namespace ExpiraDa.Users.Application.Abstractions;

/// <summary>Commits pending changes made by the Users module.</summary>
public interface IUsersUnitOfWork
{
    /// <summary>Saves all pending Users module changes.</summary>
    /// <param name="cancellationToken">A token that cancels the operation.</param>
    /// <returns>The number of state entries written to the database.</returns>
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
