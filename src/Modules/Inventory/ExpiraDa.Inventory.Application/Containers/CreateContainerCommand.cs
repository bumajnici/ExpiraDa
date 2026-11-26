using ExpiraDa.Inventory.Application.Contracts;
using ExpiraDa.Inventory.Domain.Items;
using MediatR;

namespace ExpiraDa.Inventory.Application.Containers;

/// <summary>Creates an inventory container for a user.</summary>
public sealed record CreateContainerCommand(Guid UserId, string Name, ItemSortOrder DefaultSortOrder) : IRequest<ContainerSummaryDto>;
