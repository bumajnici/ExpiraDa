using Microsoft.EntityFrameworkCore;
using ExpiraDa.Inventory.Domain.Containers;
using ExpiraDa.Inventory.Domain.Items;

namespace ExpiraDa.Inventory.Infrastructure.Persistence;

/// <summary>Provides the Inventory module's isolated EF Core persistence boundary.</summary>
public sealed class InventoryDbContext : DbContext
{
    /// <summary>Initializes the Inventory module database context.</summary>
    /// <param name="options">The configured context options.</param>
    public InventoryDbContext(DbContextOptions<InventoryDbContext> options) : base(options) { }

    /// <summary>Gets the inventory containers.</summary>
    public DbSet<InventoryContainer> Containers => Set<InventoryContainer>();
    /// <summary>Gets the tracked items.</summary>
    public DbSet<Item> Items => Set<Item>();

    /// <summary>Applies Inventory entity configurations.</summary>
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.HasDefaultSchema("inventory");
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(InventoryDbContext).Assembly);
        base.OnModelCreating(modelBuilder);
    }
}
