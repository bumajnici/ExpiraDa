using ExpiraDa.Notifications.Domain.Notifications;
using Microsoft.EntityFrameworkCore;

namespace ExpiraDa.Notifications.Infrastructure.Persistence;

/// <summary>Persists user-specific notification settings.</summary>
public sealed class NotificationSettingsRepository : INotificationSettingsRepository
{
    private readonly NotificationsDbContext _dbContext;
    /// <summary>Initializes the repository.</summary>
    public NotificationSettingsRepository(NotificationsDbContext dbContext) => _dbContext = dbContext;
    /// <inheritdoc />
    public Task<NotificationSettings?> GetByUserIdAsync(Guid userId, CancellationToken cancellationToken) =>
        _dbContext.Settings.SingleOrDefaultAsync(settings => settings.UserId == userId, cancellationToken);
    /// <inheritdoc />
    public async Task<IReadOnlyList<NotificationSettings>> GetAllAsync(CancellationToken cancellationToken) => await _dbContext.Settings.ToListAsync(cancellationToken);
    /// <inheritdoc />
    public void Add(NotificationSettings settings) => _dbContext.Settings.Add(settings);
    /// <inheritdoc />
    public void Update(NotificationSettings settings) => _dbContext.Settings.Update(settings);
}
