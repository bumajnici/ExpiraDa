using ExpiraDa.Inventory.Application.Abstractions;
using ExpiraDa.Inventory.Application.Common;
using ExpiraDa.Inventory.Application.Contracts;
using ExpiraDa.Inventory.Domain.Containers;
using MediatR;

namespace ExpiraDa.Inventory.Application.Items;

/// <summary>Creates and saves an item within an owned container.</summary>
public sealed class AddItemToContainerCommandHandler : IRequestHandler<AddItemToContainerCommand, ItemDto>
{
    private readonly IInventoryContainerRepository _containers;
    private readonly IInventoryUnitOfWork _unitOfWork;
    /// <summary>Initializes the handler.</summary>
    public AddItemToContainerCommandHandler(IInventoryContainerRepository containers, IInventoryUnitOfWork unitOfWork) { _containers = containers; _unitOfWork = unitOfWork; }
    /// <summary>Adds the requested item.</summary>
    public async Task<ItemDto> Handle(AddItemToContainerCommand request, CancellationToken cancellationToken)
    {
        var container = await _containers.GetByIdAsync(request.ContainerId, request.UserId, cancellationToken) ?? throw new InventoryResourceNotFoundException("Container was not found.");
        var item = container.AddItem(request.Name, request.Category, request.ExpirationDate, request.OpenedAt, request.PeriodAfterOpeningDays);
        _containers.Update(container);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return InventoryMappings.ToDto(item, DateOnly.FromDateTime(DateTime.UtcNow));
    }
}
