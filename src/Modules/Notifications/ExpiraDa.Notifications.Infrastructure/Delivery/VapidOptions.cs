namespace ExpiraDa.Notifications.Infrastructure.Delivery;

/// <summary>VAPID application server identity used for Web Push.</summary>
public sealed class VapidOptions
{
    /// <summary>Configuration section name.</summary>
    public const string SectionName = "Vapid";
    /// <summary>URL-safe Base64 public VAPID key exposed to browsers.</summary>
    public string PublicKey { get; set; } = string.Empty;
    /// <summary>URL-safe Base64 private VAPID key, kept secret on the server.</summary>
    public string PrivateKey { get; set; } = string.Empty;
    /// <summary>VAPID contact identity, such as a mailto: address.</summary>
    public string Subject { get; set; } = string.Empty;

    /// <summary>Whether all required VAPID settings are present.</summary>
    public bool IsConfigured => IsSet(PublicKey) && IsSet(PrivateKey) &&
        (Subject.StartsWith("mailto:", StringComparison.OrdinalIgnoreCase) || Subject.StartsWith("https://", StringComparison.OrdinalIgnoreCase));

    private static bool IsSet(string value) => !string.IsNullOrWhiteSpace(value) &&
        !value.StartsWith("replace_with_", StringComparison.OrdinalIgnoreCase);
}
