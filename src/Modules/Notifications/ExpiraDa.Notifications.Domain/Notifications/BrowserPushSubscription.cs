namespace ExpiraDa.Notifications.Domain.Notifications;

/// <summary>Stores a browser's Web Push endpoint and encryption keys for one user.</summary>
public sealed class BrowserPushSubscription
{
    /// <summary>Maximum supported push endpoint length.</summary>
    public const int EndpointMaxLength = 2048;
    /// <summary>Maximum supported encryption key length.</summary>
    public const int KeyMaxLength = 256;
    private BrowserPushSubscription() { }

    /// <summary>Gets the subscription identifier.</summary>
    public Guid Id { get; private set; }
    /// <summary>Gets the owning user identifier.</summary>
    public Guid UserId { get; private set; }
    /// <summary>Gets the push service endpoint.</summary>
    public string Endpoint { get; private set; } = string.Empty;
    /// <summary>Gets the browser's P-256 public encryption key.</summary>
    public string P256dh { get; private set; } = string.Empty;
    /// <summary>Gets the browser's authentication secret.</summary>
    public string Auth { get; private set; } = string.Empty;
    /// <summary>Gets the creation time in UTC.</summary>
    public DateTimeOffset CreatedAtUtc { get; private set; }
    /// <summary>Gets the last update time in UTC.</summary>
    public DateTimeOffset UpdatedAtUtc { get; private set; }

    /// <summary>Creates a validated browser push subscription.</summary>
    public static BrowserPushSubscription Create(Guid userId, string endpoint, string p256dh, string auth, DateTimeOffset? nowUtc = null)
    {
        Validate(userId, endpoint, p256dh, auth);
        var now = (nowUtc ?? DateTimeOffset.UtcNow).ToUniversalTime();
        return new BrowserPushSubscription
        {
            Id = Guid.NewGuid(), UserId = userId, Endpoint = endpoint.Trim(), P256dh = p256dh.Trim(), Auth = auth.Trim(),
            CreatedAtUtc = now, UpdatedAtUtc = now
        };
    }

    /// <summary>Replaces the browser encryption keys and refreshes its update timestamp.</summary>
    public void Refresh(string p256dh, string auth, DateTimeOffset? nowUtc = null)
    {
        if (string.IsNullOrWhiteSpace(p256dh) || p256dh.Length > KeyMaxLength ||
            string.IsNullOrWhiteSpace(auth) || auth.Length > KeyMaxLength)
            throw new InvalidNotificationDataException("Valid Web Push encryption keys are required.");
        P256dh = p256dh.Trim();
        Auth = auth.Trim();
        UpdatedAtUtc = (nowUtc ?? DateTimeOffset.UtcNow).ToUniversalTime();
    }

    private static void Validate(Guid userId, string endpoint, string p256dh, string auth)
    {
        if (userId == Guid.Empty) throw new InvalidNotificationDataException("A valid user identifier is required.");
        if (string.IsNullOrWhiteSpace(endpoint) || endpoint.Length > EndpointMaxLength ||
            !Uri.TryCreate(endpoint, UriKind.Absolute, out var uri) || uri.Scheme != Uri.UriSchemeHttps)
            throw new InvalidNotificationDataException("A valid HTTPS Web Push endpoint is required.");
        if (string.IsNullOrWhiteSpace(p256dh) || p256dh.Length > KeyMaxLength ||
            string.IsNullOrWhiteSpace(auth) || auth.Length > KeyMaxLength)
            throw new InvalidNotificationDataException("Valid Web Push encryption keys are required.");
    }
}
