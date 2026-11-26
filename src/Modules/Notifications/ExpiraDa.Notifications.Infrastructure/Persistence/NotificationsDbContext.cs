using Microsoft.EntityFrameworkCore;

namespace ExpiraDa.Notifications.Infrastructure.Persistence;

/// <summary>Provides the Notifications module's isolated EF Core persistence boundary.</summary>
public sealed class NotificationsDbContext : DbContext
{
    /// <summary>Initializes the Notifications module database context.</summary>
    /// <param name="options">The configured context options.</param>
    public NotificationsDbContext(DbContextOptions<NotificationsDbContext> options) : base(options) { }
}
