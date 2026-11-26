namespace ExpiraDa.Shared.Kernel.Contracts;

/// <summary>Contains the minimum inventory data needed to schedule an expiration notification.</summary>
public sealed record ExpirationItemSnapshot(Guid UserId, Guid ContainerId, Guid ItemId, string ItemName, DateOnly? EffectiveExpirationDate);
