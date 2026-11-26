using ExpiraDa.Shared.Kernel.Domain;
using ExpiraDa.Inventory.Domain.Containers;

namespace ExpiraDa.Inventory.Domain.Items;

/// <summary>Represents a product tracked in an inventory container.</summary>
public sealed class Item : Entity<Guid>
{
    private Item() : base(Guid.Empty) { }

    private Item(Guid id, Guid containerId, string name, string category, DateOnly? expirationDate,
        DateOnly? openedAt, int? periodAfterOpeningDays, DateTimeOffset now)
        : base(id)
    {
        ContainerId = containerId;
        SetDetails(name, category, expirationDate, openedAt, periodAfterOpeningDays);
        CreatedAtUtc = UpdatedAtUtc = now;
    }

    /// <summary>Gets the owning container identifier.</summary>
    public Guid ContainerId { get; private set; }
    /// <summary>Gets the item name.</summary>
    public string Name { get; private set; } = string.Empty;
    /// <summary>Gets the product category.</summary>
    public string Category { get; private set; } = string.Empty;
    /// <summary>Gets the manufacturer's expiration date.</summary>
    public DateOnly? ExpirationDate { get; private set; }
    /// <summary>Gets the date the package was opened.</summary>
    public DateOnly? OpenedAt { get; private set; }
    /// <summary>Gets the allowed number of days after opening.</summary>
    public int? PeriodAfterOpeningDays { get; private set; }
    /// <summary>Gets the UTC creation time.</summary>
    public DateTimeOffset CreatedAtUtc { get; private set; }
    /// <summary>Gets the UTC last-update time.</summary>
    public DateTimeOffset UpdatedAtUtc { get; private set; }

    /// <summary>Creates a validated item.</summary>
    public static Item Create(Guid containerId, string name, string category, DateOnly? expirationDate,
        DateOnly? openedAt = null, int? periodAfterOpeningDays = null) =>
        new(Guid.NewGuid(), containerId, name, category, expirationDate, openedAt, periodAfterOpeningDays, DateTimeOffset.UtcNow);

    /// <summary>Updates item details and its opening information.</summary>
    public void UpdateDetails(string name, string category, DateOnly? expirationDate, DateOnly? openedAt, int? periodAfterOpeningDays)
    {
        SetDetails(name, category, expirationDate, openedAt, periodAfterOpeningDays);
        UpdatedAtUtc = DateTimeOffset.UtcNow;
    }

    /// <summary>Marks the item as opened and optionally sets its PAO duration.</summary>
    public void MarkAsOpened(DateOnly openedDate, int? paoDays)
    {
        ValidatePao(paoDays);
        OpenedAt = openedDate;
        PeriodAfterOpeningDays = paoDays;
        UpdatedAtUtc = DateTimeOffset.UtcNow;
    }

    /// <summary>Calculates effective expiration, days remaining, and status for a date.</summary>
    /// <param name="today">The date used for this deterministic calculation.</param>
    /// <param name="warningThresholdDays">The inclusive number of days considered expiring soon.</param>
    public ExpirationInfo GetExpirationInfo(DateOnly today, int warningThresholdDays = 7)
    {
        if (warningThresholdDays < 0)
            throw new InvalidInventoryDataException("The warning threshold cannot be negative.");

        DateOnly? paoExpiration = OpenedAt is not null && PeriodAfterOpeningDays is not null
            ? OpenedAt.Value.AddDays(PeriodAfterOpeningDays.Value)
            : null;
        DateOnly? effectiveDate = (ExpirationDate, paoExpiration) switch
        {
            (not null, not null) => ExpirationDate.Value <= paoExpiration.Value ? ExpirationDate : paoExpiration,
            (not null, null) => ExpirationDate,
            (null, not null) => paoExpiration,
            _ => null
        };

        if (effectiveDate is null)
            return new ExpirationInfo(null, null, ExpirationStatus.Fresh);

        var daysRemaining = effectiveDate.Value.DayNumber - today.DayNumber;
        var status = daysRemaining <= 0
            ? ExpirationStatus.Expired
            : daysRemaining <= warningThresholdDays ? ExpirationStatus.ExpiringSoon : ExpirationStatus.Fresh;
        return new ExpirationInfo(effectiveDate, daysRemaining, status);
    }

    private void SetDetails(string name, string category, DateOnly? expirationDate, DateOnly? openedAt, int? paoDays)
    {
        if (ContainerId == Guid.Empty)
            throw new InvalidInventoryDataException("An item must belong to a valid container.");
        if (string.IsNullOrWhiteSpace(name) || name.Trim().Length > 200)
            throw new InvalidInventoryDataException("Item name must contain between 1 and 200 characters.");
        if (string.IsNullOrWhiteSpace(category) || category.Trim().Length > 100)
            throw new InvalidInventoryDataException("Category must contain between 1 and 100 characters.");
        ValidatePao(paoDays);
        Name = name.Trim();
        Category = category.Trim();
        ExpirationDate = expirationDate;
        OpenedAt = openedAt;
        PeriodAfterOpeningDays = paoDays;
    }

    private static void ValidatePao(int? paoDays)
    {
        if (paoDays is <= 0)
            throw new InvalidInventoryDataException("PAO duration must be greater than zero when specified.");
    }
}
