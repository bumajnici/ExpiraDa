namespace ExpiraDa.Inventory.Application.Abstractions;

/// <summary>Defines a commit boundary for Inventory module changes.</summary>
public interface IInventoryUnitOfWork
{
    /// <summary>Persists pending Inventory changes.</summary>
    Task SaveChangesAsync(CancellationToken cancellationToken);
}
