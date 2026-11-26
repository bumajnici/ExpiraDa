using ExpiraDa.Inventory.Application.Contracts;
using ExpiraDa.Inventory.Domain.Items;
using MediatR;

namespace ExpiraDa.Inventory.Application.Containers;

/// <summary>Gets one owned container with optional item search and sorting.</summary>
public sealed record GetContainerByIdQuery(Guid UserId, Guid ContainerId, string? Search, ItemSortOrder SortBy) : IRequest<ContainerDetailDto>;
