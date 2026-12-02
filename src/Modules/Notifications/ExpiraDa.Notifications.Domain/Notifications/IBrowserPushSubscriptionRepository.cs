namespace ExpiraDa.Notifications.Domain.Notifications;

/// <summary>Defines persistence operations for browser push subscriptions.</summary>
public interface IBrowserPushSubscriptionRepository
{
    /// <summary>Finds a subscription by its unique push endpoint.</summary>
    Task<BrowserPushSubscription?> GetByEndpointAsync(string endpoint, CancellationToken cancellationToken = default);
    /// <summary>Gets every subscription owned by a user.</summary>
    Task<IReadOnlyList<BrowserPushSubscription>> GetByUserIdAsync(Guid userId, CancellationToken cancellationToken = default);
    /// <summary>Adds a new browser subscription.</summary>
    Task AddAsync(BrowserPushSubscription subscription, CancellationToken cancellationToken = default);
    /// <summary>Marks a browser subscription for deletion.</summary>
    void Remove(BrowserPushSubscription subscription);
}
