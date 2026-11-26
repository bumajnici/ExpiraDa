using MediatR;

namespace ExpiraDa.Inventory.Application.Items;

/// <summary>Deletes an item from a container owned by a user.</summary>
public sealed record DeleteItemCommand(Guid UserId, Guid ItemId) : IRequest<Unit>;
