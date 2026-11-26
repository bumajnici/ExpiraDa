using ExpiraDa.Inventory.Domain.Items;

namespace ExpiraDa.WebApi.Contracts;

/// <summary>Request payload for creating a container.</summary>
public sealed record CreateContainerRequest(string Name, ItemSortOrder DefaultSortOrder = ItemSortOrder.CriticalFirst);

/// <summary>Request payload for changing a container name or default item order.</summary>
public sealed record UpdateContainerRequest(string? Name, ItemSortOrder? DefaultSortOrder);

/// <summary>Request payload for creating an item.</summary>
public sealed record CreateItemRequest(string Name, string Category, DateOnly? ExpirationDate, DateOnly? OpenedAt, int? PeriodAfterOpeningDays);

/// <summary>Request payload for replacing an item's editable fields.</summary>
public sealed record UpdateItemRequest(string Name, string Category, DateOnly? ExpirationDate, DateOnly? OpenedAt, int? PeriodAfterOpeningDays);
