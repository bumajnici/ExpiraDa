using ExpiraDa.Inventory.Application.Abstractions;
using ExpiraDa.Inventory.Domain.Containers;
using MediatR;

namespace ExpiraDa.Inventory.Application.Items;

/// <summary>Removes and saves an owned item deletion.</summary>
public sealed class DeleteItemCommandHandler : IRequestHandler<DeleteItemCommand, Unit>
{
    private readonly IInventoryContainerRepository _containers;
    private readonly IInventoryUnitOfWork _unitOfWork;
    /// <summary>Initializes the handler.</summary>
    public DeleteItemCommandHandler(IInventoryContainerRepository containers, IInventoryUnitOfWork unitOfWork) { _containers = containers; _unitOfWork = unitOfWork; }
    /// <summary>Deletes the requested item.</summary>
    public async Task<Unit> Handle(DeleteItemCommand request, CancellationToken cancellationToken)
    {
        var container = await _containers.GetByItemIdAsync(request.ItemId, request.UserId, cancellationToken) ?? throw new InventoryResourceNotFoundException("Item was not found.");
        container.RemoveItem(request.ItemId);
        _containers.Update(container);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return Unit.Value;
    }
}
