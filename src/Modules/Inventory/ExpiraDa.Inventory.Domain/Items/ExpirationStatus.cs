namespace ExpiraDa.Inventory.Domain.Items;

/// <summary>Describes an item's expiration condition for a given date.</summary>
public enum ExpirationStatus
{
    /// <summary>The item is outside the warning window.</summary>
    Fresh,
    /// <summary>The item expires within the warning window.</summary>
    ExpiringSoon,
    /// <summary>The item expires today or has already expired.</summary>
    Expired
}
