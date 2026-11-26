using ExpiraDa.Inventory.Domain.Items;

namespace ExpiraDa.Inventory.Application.Contracts;

/// <summary>Provides an inventory container overview with item status counts.</summary>
public sealed record ContainerSummaryDto(Guid Id, string Name, ItemSortOrder DefaultSortOrder, int TotalItemsCount,
    int FreshCount, int ExpiringSoonCount, int ExpiredCount, ExpirationStatus WorstStatus);
