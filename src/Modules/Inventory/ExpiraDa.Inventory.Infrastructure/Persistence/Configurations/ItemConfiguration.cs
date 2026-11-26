using ExpiraDa.Inventory.Domain.Items;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ExpiraDa.Inventory.Infrastructure.Persistence.Configurations;

/// <summary>Maps item details and their searchable inventory indexes.</summary>
public sealed class ItemConfiguration : IEntityTypeConfiguration<Item>
{
    /// <summary>Configures item columns and indexes.</summary>
    public void Configure(EntityTypeBuilder<Item> builder)
    {
        builder.ToTable("items", "inventory");
        builder.HasKey(item => item.Id);
        builder.Property(item => item.Id).ValueGeneratedNever();
        builder.Property(item => item.ContainerId).IsRequired();
        builder.Property(item => item.Name).HasMaxLength(200).IsRequired();
        builder.Property(item => item.Category).HasMaxLength(100).IsRequired();
        builder.Property(item => item.ExpirationDate);
        builder.Property(item => item.OpenedAt);
        builder.Property(item => item.PeriodAfterOpeningDays);
        builder.Property(item => item.CreatedAtUtc).IsRequired();
        builder.Property(item => item.UpdatedAtUtc).IsRequired();
        builder.HasIndex(item => new { item.ContainerId, item.Name }).HasDatabaseName("IX_inventory_items_container_name");
        builder.HasIndex(item => item.ExpirationDate).HasDatabaseName("IX_inventory_items_expiration_date");
    }
}
