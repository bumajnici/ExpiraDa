using ExpiraDa.Notifications.Application.Abstractions;

namespace ExpiraDa.Notifications.Infrastructure.Persistence;

/// <summary>Commits Notifications changes through its module context.</summary>
public sealed class NotificationsUnitOfWork : INotificationsUnitOfWork
{
    private readonly NotificationsDbContext _dbContext;
    /// <summary>Initializes the unit of work.</summary>
    public NotificationsUnitOfWork(NotificationsDbContext dbContext) => _dbContext = dbContext;
    /// <inheritdoc />
    public Task SaveChangesAsync(CancellationToken cancellationToken) => _dbContext.SaveChangesAsync(cancellationToken);
}
