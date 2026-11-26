using ExpiraDa.Inventory.Application.Contracts;
using ExpiraDa.Inventory.Domain.Containers;
using MediatR;

namespace ExpiraDa.Inventory.Application.Containers;

/// <summary>Gets containers owned by a user in the requested order.</summary>
public sealed record GetUserContainersQuery(Guid UserId, ListSortOrder SortOrder) : IRequest<IReadOnlyList<ContainerSummaryDto>>;
