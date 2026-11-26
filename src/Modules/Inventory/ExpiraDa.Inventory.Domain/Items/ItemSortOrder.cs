namespace ExpiraDa.Inventory.Domain.Items;

/// <summary>Defines how items inside a container are ordered.</summary>
public enum ItemSortOrder
{
    /// <summary>Orders items by expiration severity and date.</summary>
    CriticalFirst,
    /// <summary>Orders items by nearest effective expiration date.</summary>
    ExpirationDate,
    /// <summary>Orders items by name.</summary>
    Name
}
