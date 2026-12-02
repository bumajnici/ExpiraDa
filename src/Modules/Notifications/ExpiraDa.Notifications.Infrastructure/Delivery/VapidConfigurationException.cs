namespace ExpiraDa.Notifications.Infrastructure.Delivery;

/// <summary>Indicates that VAPID keys are unavailable or invalid.</summary>
public sealed class VapidConfigurationException(string message) : Exception(message);
