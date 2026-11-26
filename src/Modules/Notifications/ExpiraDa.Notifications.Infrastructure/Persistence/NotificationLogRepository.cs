using ExpiraDa.Notifications.Domain.Notifications;
using Microsoft.EntityFrameworkCore;

namespace ExpiraDa.Notifications.Infrastructure.Persistence;

/// <summary>Persists user-owned notification history.</summary>
public sealed class NotificationLogRepository : INotificationLogRepository
{
    private readonly NotificationsDbContext _dbContext;
    /// <summary>Initializes the repository.</summary>
    public NotificationLogRepository(NotificationsDbContext dbContext) => _dbContext = dbContext;
    /// <inheritdoc />
    public Task<NotificationLog?> GetByIdAsync(Guid id, Guid userId, CancellationToken cancellationToken) =>
        _dbContext.Logs.SingleOrDefaultAsync(log => log.Id == id && log.UserId == userId, cancellationToken);
    /// <inheritdoc />
    public async Task<IReadOnlyList<NotificationLog>> GetHistoryAsync(Guid userId, bool unreadOnly, int take, CancellationToken cancellationToken)
    {
        var query = _dbContext.Logs.Where(log => log.UserId == userId);
        if (unreadOnly) query = query.Where(log => !log.IsRead);
        return await query.OrderByDescending(log => log.CreatedAtUtc).Take(take).ToListAsync(cancellationToken);
    }
    /// <inheritdoc />
    public Task<NotificationLog?> GetLatestForItemAsync(Guid userId, Guid itemId, NotificationType type, CancellationToken cancellationToken) =>
        _dbContext.Logs.Where(log => log.UserId == userId && log.RelatedItemId == itemId && log.Type == type)
            .OrderByDescending(log => log.CreatedAtUtc).FirstOrDefaultAsync(cancellationToken);
    /// <inheritdoc />
    public void Add(NotificationLog log) => _dbContext.Logs.Add(log);
}
