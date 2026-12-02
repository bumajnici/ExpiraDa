namespace ExpiraDa.Notifications.Infrastructure.Delivery;

/// <summary>Controls the periodic expiration notification worker.</summary>
public sealed class ExpirationCheckOptions
{
    /// <summary>Configuration section name.</summary>
    public const string SectionName = "Notifications:ExpirationCheck";
    /// <summary>Whether the hosted check is active.</summary>
    public bool Enabled { get; set; }
    /// <summary>Minutes between checks; non-positive values fall back to one hour.</summary>
    public int IntervalMinutes { get; set; } = 60;
}
