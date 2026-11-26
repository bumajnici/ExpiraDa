using ExpiraDa.Inventory.Domain.Containers;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ExpiraDa.Inventory.Infrastructure.Persistence.Configurations;

/// <summary>Maps inventory containers and their owned item collection.</summary>
public sealed class InventoryContainerConfiguration : IEntityTypeConfiguration<InventoryContainer>
{
    /// <summary>Configures container columns, indexes, and cascading item relationship.</summary>
    public void Configure(EntityTypeBuilder<InventoryContainer> builder)
    {
        builder.ToTable("containers", "inventory");
        builder.HasKey(container => container.Id);
        builder.Property(container => container.Id).ValueGeneratedNever();
        builder.Property(container => container.UserId).IsRequired();
        builder.Property(container => container.Name).HasMaxLength(120).IsRequired();
        builder.Property(container => container.DefaultSortOrder).HasConversion<int>().IsRequired();
        builder.Property(container => container.CreatedAtUtc).IsRequired();
        builder.Property(container => container.UpdatedAtUtc).IsRequired();
        builder.HasIndex(container => new { container.UserId, container.Name }).HasDatabaseName("IX_inventory_containers_user_name");
        builder.HasMany(container => container.Items).WithOne().HasForeignKey(item => item.ContainerId)
            .OnDelete(DeleteBehavior.Cascade);
        builder.Navigation(container => container.Items).UsePropertyAccessMode(PropertyAccessMode.Field);
    }
}
