using MediatR;

namespace ExpiraDa.Inventory.Application.Containers;

/// <summary>Deletes a container owned by a user and its items.</summary>
public sealed record DeleteContainerCommand(Guid UserId, Guid ContainerId) : IRequest<Unit>;
