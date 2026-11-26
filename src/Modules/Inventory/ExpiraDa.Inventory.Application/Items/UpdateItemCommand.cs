using ExpiraDa.Inventory.Application.Contracts;
using MediatR;

namespace ExpiraDa.Inventory.Application.Items;

/// <summary>Replaces an item's editable details for its owning user.</summary>
public sealed record UpdateItemCommand(Guid UserId, Guid ItemId, string Name, string Category,
    DateOnly? ExpirationDate, DateOnly? OpenedAt, int? PeriodAfterOpeningDays) : IRequest<ItemDto>;
