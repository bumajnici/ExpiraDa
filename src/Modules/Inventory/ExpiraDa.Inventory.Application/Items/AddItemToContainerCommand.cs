using ExpiraDa.Inventory.Application.Contracts;
using MediatR;

namespace ExpiraDa.Inventory.Application.Items;

/// <summary>Adds an item to a container owned by a user.</summary>
public sealed record AddItemToContainerCommand(Guid UserId, Guid ContainerId, string Name, string Category,
    DateOnly? ExpirationDate, DateOnly? OpenedAt, int? PeriodAfterOpeningDays) : IRequest<ItemDto>;
