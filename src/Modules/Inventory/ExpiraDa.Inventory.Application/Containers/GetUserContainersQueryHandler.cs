using ExpiraDa.Inventory.Application.Abstractions;
using ExpiraDa.Inventory.Application.Common;
using ExpiraDa.Inventory.Application.Contracts;
using ExpiraDa.Inventory.Application.Exceptions;
using ExpiraDa.Inventory.Domain.Containers;
using ExpiraDa.Inventory.Domain.Items;
using MediatR;

namespace ExpiraDa.Inventory.Application.Containers;

/// <summary>Returns a user's containers with status counters.</summary>
public sealed class GetUserContainersQueryHandler : IRequestHandler<GetUserContainersQuery, IReadOnlyList<ContainerSummaryDto>>
{
    private readonly IInventoryContainerRepository _containers;
    /// <summary>Initializes the handler.</summary>
    public GetUserContainersQueryHandler(IInventoryContainerRepository containers) => _containers = containers;
    /// <summary>Loads, summarizes, and orders the user's containers.</summary>
    public async Task<IReadOnlyList<ContainerSummaryDto>> Handle(GetUserContainersQuery request, CancellationToken cancellationToken)
    {
        if (!Enum.IsDefined(request.SortOrder)) throw new InvalidInventoryRequestException("The selected container sort order is not supported.");
        var today = DateOnly.FromDateTime(DateTime.UtcNow);
        var containers = await _containers.GetByUserIdAsync(request.UserId, cancellationToken);
        var summaries = containers.Select(container => (Container: container, Summary: InventoryMappings.ToSummary(container, today)));
        IOrderedEnumerable<(InventoryContainer Container, ContainerSummaryDto Summary)> ordered = request.SortOrder switch
        {
            ListSortOrder.CriticalFirst => summaries.OrderByDescending(entry => entry.Summary.WorstStatus).ThenBy(entry => entry.Summary.Name, StringComparer.OrdinalIgnoreCase),
            ListSortOrder.ExpirationDate => summaries
                .OrderBy(entry => entry.Container.Items.Select(item => item.GetExpirationInfo(today).EffectiveExpirationDate).Where(date => date.HasValue).Min() is null)
                .ThenBy(entry => entry.Container.Items.Select(item => item.GetExpirationInfo(today).EffectiveExpirationDate).Where(date => date.HasValue).Min()),
            _ => summaries.OrderBy(entry => entry.Summary.Name, StringComparer.OrdinalIgnoreCase)
        };
        return ordered.Select(entry => entry.Summary).ToArray();
    }
}
