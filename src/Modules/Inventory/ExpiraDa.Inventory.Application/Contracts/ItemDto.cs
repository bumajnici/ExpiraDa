using ExpiraDa.Inventory.Domain.Items;

namespace ExpiraDa.Inventory.Application.Contracts;

/// <summary>Provides item details and its calculated expiration state.</summary>
public sealed record ItemDto(Guid Id, Guid ContainerId, string Name, string Category, DateOnly? ExpirationDate,
    DateOnly? OpenedAt, int? PeriodAfterOpeningDays, DateOnly? EffectiveExpirationDate, int? DaysRemaining, ExpirationStatus Status);
