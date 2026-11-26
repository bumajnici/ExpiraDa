using ExpiraDa.Inventory.Domain.Containers;
using Microsoft.EntityFrameworkCore;

namespace ExpiraDa.Inventory.Infrastructure.Persistence;

/// <summary>Persists containers while enforcing ownership in every read.</summary>
public sealed class InventoryContainerRepository : IInventoryContainerRepository
{
    private readonly InventoryDbContext _dbContext;
    /// <summary>Initializes the repository.</summary>
    public InventoryContainerRepository(InventoryDbContext dbContext) => _dbContext = dbContext;
    /// <inheritdoc />
    public async Task<IReadOnlyList<InventoryContainer>> GetByUserIdAsync(Guid userId, CancellationToken cancellationToken) =>
        await _dbContext.Containers.Include(container => container.Items).Where(container => container.UserId == userId).ToListAsync(cancellationToken);
    /// <inheritdoc />
    public Task<InventoryContainer?> GetByIdAsync(Guid containerId, Guid userId, CancellationToken cancellationToken) =>
        _dbContext.Containers.Include(container => container.Items).SingleOrDefaultAsync(container => container.Id == containerId && container.UserId == userId, cancellationToken);
    /// <inheritdoc />
    public Task<InventoryContainer?> GetByItemIdAsync(Guid itemId, Guid userId, CancellationToken cancellationToken) =>
        _dbContext.Containers.Include(container => container.Items).SingleOrDefaultAsync(container => container.UserId == userId && container.Items.Any(item => item.Id == itemId), cancellationToken);
    /// <inheritdoc />
    public void Add(InventoryContainer container) => _dbContext.Containers.Add(container);
    /// <inheritdoc />
    public void Update(InventoryContainer container) => _dbContext.Containers.Update(container);
    /// <inheritdoc />
    public void Remove(InventoryContainer container) => _dbContext.Containers.Remove(container);
}
