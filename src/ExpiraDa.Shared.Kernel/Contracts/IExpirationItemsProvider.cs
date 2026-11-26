namespace ExpiraDa.Shared.Kernel.Contracts;

/// <summary>Provides expiration facts across the module boundary without exposing Inventory entities.</summary>
public interface IExpirationItemsProvider
{
    /// <summary>Gets items with an effective expiration date for notification processing.</summary>
    Task<IReadOnlyList<ExpirationItemSnapshot>> GetExpiringItemsAsync(CancellationToken cancellationToken);
}
