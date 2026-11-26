using ExpiraDa.Inventory.Domain.Items;

namespace ExpiraDa.Inventory.Application.Contracts;

/// <summary>Provides a container and its filtered and sorted items.</summary>
public sealed record ContainerDetailDto(Guid Id, string Name, ItemSortOrder DefaultSortOrder, IReadOnlyList<ItemDto> Items);
