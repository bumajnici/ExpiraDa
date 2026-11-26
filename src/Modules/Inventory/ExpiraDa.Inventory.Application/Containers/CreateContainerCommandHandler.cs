using System.ComponentModel.DataAnnotations;
using ExpiraDa.Inventory.Application.Abstractions;
using ExpiraDa.Inventory.Application.Common;
using ExpiraDa.Inventory.Application.Contracts;
using ExpiraDa.Inventory.Application.Exceptions;
using ExpiraDa.Inventory.Domain.Containers;
using ExpiraDa.Inventory.Domain.Items;
using MediatR;

namespace ExpiraDa.Inventory.Application.Containers;

/// <summary>Validates and persists a new inventory container.</summary>
public sealed class CreateContainerCommandHandler : IRequestHandler<CreateContainerCommand, ContainerSummaryDto>
{
    private readonly IInventoryContainerRepository _containers;
    private readonly IInventoryUnitOfWork _unitOfWork;
    /// <summary>Initializes the handler.</summary>
    public CreateContainerCommandHandler(IInventoryContainerRepository containers, IInventoryUnitOfWork unitOfWork) { _containers = containers; _unitOfWork = unitOfWork; }
    /// <summary>Creates the requested container.</summary>
    public async Task<ContainerSummaryDto> Handle(CreateContainerCommand request, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(request.Name) || request.Name.Trim().Length > 120) throw new ValidationException("Container name must contain between 1 and 120 characters.");
        if (!Enum.IsDefined(request.DefaultSortOrder)) throw new InvalidInventoryRequestException("The selected item sort order is not supported.");
        var container = InventoryContainer.Create(request.UserId, request.Name, request.DefaultSortOrder);
        _containers.Add(container);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return InventoryMappings.ToSummary(container, DateOnly.FromDateTime(DateTime.UtcNow));
    }
}
