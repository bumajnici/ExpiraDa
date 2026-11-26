namespace ExpiraDa.Inventory.Domain.Items;

/// <summary>Contains the effective expiration date and status for an item.</summary>
/// <param name="EffectiveExpirationDate">The earliest configured expiration date, if any.</param>
/// <param name="DaysRemaining">Signed days until expiration; negative values indicate days past expiration.</param>
/// <param name="Status">The item's status on the evaluated date.</param>
public sealed record ExpirationInfo(DateOnly? EffectiveExpirationDate, int? DaysRemaining, ExpirationStatus Status);
