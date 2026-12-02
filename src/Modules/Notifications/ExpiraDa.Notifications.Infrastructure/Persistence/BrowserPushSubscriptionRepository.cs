using ExpiraDa.Notifications.Domain.Notifications;
using Microsoft.EntityFrameworkCore;

namespace ExpiraDa.Notifications.Infrastructure.Persistence;

/// <summary>Persists browser subscriptions owned by the Notifications module.</summary>
public sealed class BrowserPushSubscriptionRepository(NotificationsDbContext dbContext) : IBrowserPushSubscriptionRepository
{
    /// <inheritdoc />
    public Task<BrowserPushSubscription?> GetByEndpointAsync(string endpoint, CancellationToken cancellationToken = default) =>
        dbContext.PushSubscriptions.SingleOrDefaultAsync(subscription => subscription.Endpoint == endpoint, cancellationToken);

    /// <inheritdoc />
    public async Task<IReadOnlyList<BrowserPushSubscription>> GetByUserIdAsync(Guid userId, CancellationToken cancellationToken = default) =>
        await dbContext.PushSubscriptions.Where(subscription => subscription.UserId == userId).ToListAsync(cancellationToken);

    /// <inheritdoc />
    public async Task AddAsync(BrowserPushSubscription subscription, CancellationToken cancellationToken = default) =>
        await dbContext.PushSubscriptions.AddAsync(subscription, cancellationToken);

    /// <inheritdoc />
    public void Remove(BrowserPushSubscription subscription) => dbContext.PushSubscriptions.Remove(subscription);
}
