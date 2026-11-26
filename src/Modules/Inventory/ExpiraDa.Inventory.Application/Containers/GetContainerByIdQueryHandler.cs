using ExpiraDa.Inventory.Application.Abstractions;
using ExpiraDa.Inventory.Application.Common;
using ExpiraDa.Inventory.Application.Contracts;
using ExpiraDa.Inventory.Application.Exceptions;
using ExpiraDa.Inventory.Domain.Containers;
using ExpiraDa.Inventory.Domain.Items;
using MediatR;

namespace ExpiraDa.Inventory.Application.Containers;

/// <summary>Loads a user's container and its matching items.</summary>
public sealed class GetContainerByIdQueryHandler : IRequestHandler<GetContainerByIdQuery, ContainerDetailDto>
{
    private readonly IInventoryContainerRepository _containers;
    /// <summary>Initializes the handler.</summary>
    public GetContainerByIdQueryHandler(IInventoryContainerRepository containers) => _containers = containers;
    /// <summary>Filters and sorts the requested container's items.</summary>
    public async Task<ContainerDetailDto> Handle(GetContainerByIdQuery request, CancellationToken cancellationToken)
    {
        if (!Enum.IsDefined(request.SortBy)) throw new InvalidInventoryRequestException("The selected item sort order is not supported.");
        var container = await _containers.GetByIdAsync(request.ContainerId, request.UserId, cancellationToken) ?? throw new InventoryResourceNotFoundException("Container was not found.");
        var today = DateOnly.FromDateTime(DateTime.UtcNow);
        var items = container.Items.AsEnumerable();
        if (!string.IsNullOrWhiteSpace(request.Search))
        {
            var search = request.Search.Trim();
            items = items.Where(item => item.Name.Contains(search, StringComparison.OrdinalIgnoreCase) || item.Category.Contains(search, StringComparison.OrdinalIgnoreCase));
        }
        var mappedItems = InventoryMappings.SortItems(items, request.SortBy, today).Select(item => InventoryMappings.ToDto(item, today)).ToArray();
        return new ContainerDetailDto(container.Id, container.Name, container.DefaultSortOrder, mappedItems);
    }
}
