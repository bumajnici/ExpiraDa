namespace ExpiraDa.Inventory.Domain.Containers;

/// <summary>Defines how a user's inventory containers are ordered.</summary>
public enum ListSortOrder
{
    /// <summary>Orders containers by name.</summary>
    Alphabetical,
    /// <summary>Orders containers by their most urgent item.</summary>
    CriticalFirst,
    /// <summary>Orders containers by their nearest effective expiration date.</summary>
    ExpirationDate
}
