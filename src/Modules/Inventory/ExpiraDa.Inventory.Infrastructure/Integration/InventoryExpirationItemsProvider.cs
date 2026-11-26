using ExpiraDa.Inventory.Infrastructure.Persistence;
using ExpiraDa.Shared.Kernel.Contracts;
using Microsoft.EntityFrameworkCore;

namespace ExpiraDa.Inventory.Infrastructure.Integration;

/// <summary>Exposes only expiration snapshots to other modules, never Inventory entities.</summary>
public sealed class InventoryExpirationItemsProvider : IExpirationItemsProvider
{
    private readonly InventoryDbContext _dbContext;
    /// <summary>Initializes the provider.</summary>
    public InventoryExpirationItemsProvider(InventoryDbContext dbContext) => _dbContext = dbContext;
    /// <inheritdoc />
    public async Task<IReadOnlyList<ExpirationItemSnapshot>> GetExpiringItemsAsync(CancellationToken cancellationToken)
    {
        var today = DateOnly.FromDateTime(DateTime.UtcNow);
        var containers = await _dbContext.Containers.AsNoTracking().Include(container => container.Items).ToListAsync(cancellationToken);
        return containers.SelectMany(container => container.Items.Select(item =>
                (container.UserId, container.Id, Item: item, Expiration: item.GetExpirationInfo(today).EffectiveExpirationDate)))
            .Where(row => row.Expiration is not null)
            .Select(row => new ExpirationItemSnapshot(row.UserId, row.Id, row.Item.Id, row.Item.Name, row.Expiration))
            .ToArray();
    }
}
