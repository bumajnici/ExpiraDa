namespace ExpiraDa.Shared.Kernel.Contracts;

/// <summary>Provides the current email address for a user without exposing Users persistence to other modules.</summary>
public interface IUserEmailAddressProvider
{
    /// <summary>Looks up a user's current email address.</summary>
    /// <param name="userId">The user identifier.</param>
    /// <param name="cancellationToken">Cancels the lookup.</param>
    /// <returns>The current email address, or null if the user does not exist.</returns>
    Task<string?> GetEmailAddressAsync(Guid userId, CancellationToken cancellationToken = default);
}
