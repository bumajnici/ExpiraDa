using ExpiraDa.Notifications.Domain.Notifications;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ExpiraDa.Notifications.Infrastructure.Persistence.Configurations;

/// <summary>Maps notification history entries and lookup indexes.</summary>
public sealed class NotificationLogConfiguration : IEntityTypeConfiguration<NotificationLog>
{
    /// <summary>Configures log columns and history/deduplication indexes.</summary>
    public void Configure(EntityTypeBuilder<NotificationLog> builder)
    {
        builder.ToTable("logs", "notifications");
        builder.HasKey(log => log.Id);
        builder.Property(log => log.Id).ValueGeneratedNever();
        builder.Property(log => log.UserId).IsRequired();
        builder.Property(log => log.Type).HasConversion<int>().IsRequired();
        builder.Property(log => log.Title).HasMaxLength(160).IsRequired();
        builder.Property(log => log.Message).HasMaxLength(2000).IsRequired();
        builder.Property(log => log.RelatedItemId);
        builder.Property(log => log.RelatedContainerId);
        builder.Property(log => log.CreatedAtUtc).IsRequired();
        builder.Property(log => log.IsRead).IsRequired();
        builder.HasIndex(log => new { log.UserId, log.CreatedAtUtc }).HasDatabaseName("IX_notifications_logs_user_created");
        builder.HasIndex(log => new { log.UserId, log.RelatedItemId, log.Type, log.CreatedAtUtc }).HasDatabaseName("IX_notifications_logs_item_type_created");
    }
}
