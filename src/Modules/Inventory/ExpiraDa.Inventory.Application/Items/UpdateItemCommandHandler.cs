using ExpiraDa.Inventory.Application.Abstractions;
using ExpiraDa.Inventory.Application.Common;
using ExpiraDa.Inventory.Application.Contracts;
using ExpiraDa.Inventory.Domain.Containers;
using MediatR;

namespace ExpiraDa.Inventory.Application.Items;

/// <summary>Updates an item only within a container owned by the caller.</summary>
public sealed class UpdateItemCommandHandler : IRequestHandler<UpdateItemCommand, ItemDto>
{
    private readonly IInventoryContainerRepository _containers;
    private readonly IInventoryUnitOfWork _unitOfWork;
    /// <summary>Initializes the handler.</summary>
    public UpdateItemCommandHandler(IInventoryContainerRepository containers, IInventoryUnitOfWork unitOfWork) { _containers = containers; _unitOfWork = unitOfWork; }
    /// <summary>Applies and saves the requested item changes.</summary>
    public async Task<ItemDto> Handle(UpdateItemCommand request, CancellationToken cancellationToken)
    {
        var container = await _containers.GetByItemIdAsync(request.ItemId, request.UserId, cancellationToken) ?? throw new InventoryResourceNotFoundException("Item was not found.");
        var item = container.UpdateItem(request.ItemId, request.Name, request.Category, request.ExpirationDate, request.OpenedAt, request.PeriodAfterOpeningDays);
        _containers.Update(container);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return InventoryMappings.ToDto(item, DateOnly.FromDateTime(DateTime.UtcNow));
    }
}
