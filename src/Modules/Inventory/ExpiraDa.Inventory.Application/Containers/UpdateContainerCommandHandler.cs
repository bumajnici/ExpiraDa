using System.ComponentModel.DataAnnotations;
using ExpiraDa.Inventory.Application.Abstractions;
using ExpiraDa.Inventory.Application.Common;
using ExpiraDa.Inventory.Application.Contracts;
using ExpiraDa.Inventory.Application.Exceptions;
using ExpiraDa.Inventory.Domain.Containers;
using MediatR;

namespace ExpiraDa.Inventory.Application.Containers;

/// <summary>Validates and saves container display settings.</summary>
public sealed class UpdateContainerCommandHandler : IRequestHandler<UpdateContainerCommand, ContainerSummaryDto>
{
    private readonly IInventoryContainerRepository _containers;
    private readonly IInventoryUnitOfWork _unitOfWork;
    /// <summary>Initializes the handler.</summary>
    public UpdateContainerCommandHandler(IInventoryContainerRepository containers, IInventoryUnitOfWork unitOfWork) { _containers = containers; _unitOfWork = unitOfWork; }
    /// <summary>Applies the supplied container changes.</summary>
    public async Task<ContainerSummaryDto> Handle(UpdateContainerCommand request, CancellationToken cancellationToken)
    {
        if (request.Name is null && request.DefaultSortOrder is null) throw new ValidationException("At least one container field must be supplied.");
        if (request.Name is not null && (string.IsNullOrWhiteSpace(request.Name) || request.Name.Trim().Length > 120)) throw new ValidationException("Container name must contain between 1 and 120 characters.");
        if (request.DefaultSortOrder is { } sort && !Enum.IsDefined(sort)) throw new InvalidInventoryRequestException("The selected item sort order is not supported.");
        var container = await _containers.GetByIdAsync(request.ContainerId, request.UserId, cancellationToken) ?? throw new InventoryResourceNotFoundException("Container was not found.");
        if (request.Name is not null) container.Rename(request.Name);
        if (request.DefaultSortOrder is { } order) container.UpdateSortOrder(order);
        _containers.Update(container);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return InventoryMappings.ToSummary(container, DateOnly.FromDateTime(DateTime.UtcNow));
    }
}
