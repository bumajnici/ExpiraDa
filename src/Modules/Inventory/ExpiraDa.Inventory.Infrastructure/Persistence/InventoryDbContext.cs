using Microsoft.EntityFrameworkCore;

namespace ExpiraDa.Inventory.Infrastructure.Persistence;

/// <summary>Provides the Inventory module's isolated EF Core persistence boundary.</summary>
public sealed class InventoryDbContext : DbContext
{
    /// <summary>Initializes the Inventory module database context.</summary>
    /// <param name="options">The configured context options.</param>
    public InventoryDbContext(DbContextOptions<InventoryDbContext> options) : base(options) { }
}
