namespace ExpiraDa.Notifications.Domain.Notifications;

/// <summary>Indicates that a browser subscription endpoint belongs to another account.</summary>
public sealed class PushSubscriptionAlreadyClaimedException() : Exception("This push subscription is already linked to another account.");
