using ExpiraDa.Notifications.Domain.Notifications;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ExpiraDa.Notifications.Infrastructure.Persistence.Configurations;

/// <summary>Maps browser push subscriptions in the Notifications schema.</summary>
public sealed class BrowserPushSubscriptionConfiguration : IEntityTypeConfiguration<BrowserPushSubscription>
{
    /// <inheritdoc />
    public void Configure(EntityTypeBuilder<BrowserPushSubscription> builder)
    {
        builder.ToTable("push_subscriptions", "notifications");
        builder.HasKey(subscription => subscription.Id);
        builder.Property(subscription => subscription.Id).ValueGeneratedNever();
        builder.Property(subscription => subscription.UserId).IsRequired();
        builder.Property(subscription => subscription.Endpoint).HasMaxLength(BrowserPushSubscription.EndpointMaxLength).IsRequired();
        builder.Property(subscription => subscription.P256dh).HasMaxLength(BrowserPushSubscription.KeyMaxLength).IsRequired();
        builder.Property(subscription => subscription.Auth).HasMaxLength(BrowserPushSubscription.KeyMaxLength).IsRequired();
        builder.Property(subscription => subscription.CreatedAtUtc).IsRequired();
        builder.Property(subscription => subscription.UpdatedAtUtc).IsRequired();
        builder.HasIndex(subscription => subscription.Endpoint).IsUnique().HasDatabaseName("IX_notifications_push_subscriptions_endpoint");
        builder.HasIndex(subscription => subscription.UserId).HasDatabaseName("IX_notifications_push_subscriptions_user_id");
    }
}
