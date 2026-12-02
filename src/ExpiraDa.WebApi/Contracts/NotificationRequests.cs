namespace ExpiraDa.WebApi.Contracts;

/// <summary>Request payload for notification preferences.</summary>
public sealed record UpdateNotificationSettingsRequest(bool WebPushEnabled, bool EmailEnabled,
    int FirstWarningDaysBefore, int RepeatExpiredIntervalDays);

/// <summary>Browser Push API subscription returned by PushManager.subscribe.</summary>
public sealed record SavePushSubscriptionRequest(string Endpoint, PushSubscriptionKeys Keys);

/// <summary>Encryption keys associated with a browser push endpoint.</summary>
public sealed record PushSubscriptionKeys(string P256dh, string Auth);

/// <summary>Public VAPID key used by browsers to create push subscriptions.</summary>
public sealed record VapidPublicKeyResponse(string PublicKey);
