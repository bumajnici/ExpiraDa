using ExpiraDa.Inventory.Application.Abstractions;
using ExpiraDa.Inventory.Domain.Containers;
using MediatR;

namespace ExpiraDa.Inventory.Application.Containers;

/// <summary>Deletes a user's container.</summary>
public sealed class DeleteContainerCommandHandler : IRequestHandler<DeleteContainerCommand, Unit>
{
    private readonly IInventoryContainerRepository _containers;
    private readonly IInventoryUnitOfWork _unitOfWork;
    /// <summary>Initializes the handler.</summary>
    public DeleteContainerCommandHandler(IInventoryContainerRepository containers, IInventoryUnitOfWork unitOfWork) { _containers = containers; _unitOfWork = unitOfWork; }
    /// <summary>Removes the requested container.</summary>
    public async Task<Unit> Handle(DeleteContainerCommand request, CancellationToken cancellationToken)
    {
        var container = await _containers.GetByIdAsync(request.ContainerId, request.UserId, cancellationToken) ?? throw new InventoryResourceNotFoundException("Container was not found.");
        _containers.Remove(container);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return Unit.Value;
    }
}
