using ExpiraDa.Inventory.Application.Contracts;
using ExpiraDa.Inventory.Domain.Items;
using MediatR;

namespace ExpiraDa.Inventory.Application.Containers;

/// <summary>Updates a user's container name and/or its default sort order.</summary>
public sealed record UpdateContainerCommand(Guid UserId, Guid ContainerId, string? Name, ItemSortOrder? DefaultSortOrder) : IRequest<ContainerSummaryDto>;
