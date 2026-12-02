using Microsoft.EntityFrameworkCore;
using ExpiraDa.Notifications.Domain.Notifications;

namespace ExpiraDa.Notifications.Infrastructure.Persistence;

/// <summary>Provides the Notifications module's isolated EF Core persistence boundary.</summary>
public sealed class NotificationsDbContext : DbContext
{
    /// <summary>Initializes the Notifications module database context.</summary>
    /// <param name="options">The configured context options.</param>
    public NotificationsDbContext(DbContextOptions<NotificationsDbContext> options) : base(options) { }

    /// <summary>Gets user notification settings.</summary>
    public DbSet<NotificationSettings> Settings => Set<NotificationSettings>();
    /// <summary>Gets notification history entries.</summary>
    public DbSet<NotificationLog> Logs => Set<NotificationLog>();
    /// <summary>Gets per-browser push subscriptions.</summary>
    public DbSet<BrowserPushSubscription> PushSubscriptions => Set<BrowserPushSubscription>();

    /// <summary>Applies Notifications entity configurations in its database schema.</summary>
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.HasDefaultSchema("notifications");
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(NotificationsDbContext).Assembly);
        base.OnModelCreating(modelBuilder);
    }
}
