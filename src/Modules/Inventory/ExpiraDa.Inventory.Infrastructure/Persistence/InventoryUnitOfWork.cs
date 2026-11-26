using ExpiraDa.Inventory.Application.Abstractions;

namespace ExpiraDa.Inventory.Infrastructure.Persistence;

/// <summary>Commits Inventory changes through its module context.</summary>
public sealed class InventoryUnitOfWork : IInventoryUnitOfWork
{
    private readonly InventoryDbContext _dbContext;
    /// <summary>Initializes the unit of work.</summary>
    public InventoryUnitOfWork(InventoryDbContext dbContext) => _dbContext = dbContext;
    /// <inheritdoc />
    public Task SaveChangesAsync(CancellationToken cancellationToken) => _dbContext.SaveChangesAsync(cancellationToken);
}
