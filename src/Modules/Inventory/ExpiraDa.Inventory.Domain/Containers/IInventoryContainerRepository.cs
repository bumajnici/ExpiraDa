namespace ExpiraDa.Inventory.Domain.Containers;

/// <summary>Defines persistence operations for containers visible to a specific user.</summary>
public interface IInventoryContainerRepository
{
    /// <summary>Gets all containers owned by a user, including their items.</summary>
    Task<IReadOnlyList<InventoryContainer>> GetByUserIdAsync(Guid userId, CancellationToken cancellationToken);
    /// <summary>Gets one container only when it belongs to the specified user.</summary>
    Task<InventoryContainer?> GetByIdAsync(Guid containerId, Guid userId, CancellationToken cancellationToken);
    /// <summary>Gets the owning container of an item only when it belongs to the specified user.</summary>
    Task<InventoryContainer?> GetByItemIdAsync(Guid itemId, Guid userId, CancellationToken cancellationToken);
    /// <summary>Adds a new container.</summary>
    void Add(InventoryContainer container);
    /// <summary>Marks a container as modified.</summary>
    void Update(InventoryContainer container);
    /// <summary>Removes a container and its items.</summary>
    void Remove(InventoryContainer container);
}
