using ExpiraDa.Inventory.Domain.Containers;
using ExpiraDa.Inventory.Domain.Items;
using Xunit;

namespace ExpiraDa.Inventory.UnitTests;

public sealed class ItemExpirationTests
{
    private static readonly DateOnly Today = new(2026, 5, 20);

    [Fact]
    public void EffectiveExpirationDate_UsesEarlierOfManufacturerAndPaoDates()
    {
        var item = Item.Create(Guid.NewGuid(), "Cream", "Care", new DateOnly(2026, 6, 10),
            new DateOnly(2026, 5, 1), 30);

        var result = item.GetExpirationInfo(Today, warningThresholdDays: 14);

        Assert.Equal(new DateOnly(2026, 5, 31), result.EffectiveExpirationDate);
        Assert.Equal(11, result.DaysRemaining);
        Assert.Equal(ExpirationStatus.ExpiringSoon, result.Status);
    }

    [Fact]
    public void EffectiveExpirationDate_UsesPaoWhenManufacturerDateIsMissing()
    {
        var item = Item.Create(Guid.NewGuid(), "Opened item", "Care", null, new DateOnly(2026, 5, 15), 10);

        var result = item.GetExpirationInfo(Today);

        Assert.Equal(new DateOnly(2026, 5, 25), result.EffectiveExpirationDate);
        Assert.Equal(5, result.DaysRemaining);
        Assert.Equal(ExpirationStatus.ExpiringSoon, result.Status);
    }

    [Fact]
    public void EffectiveExpirationDate_UsesManufacturerDateWhenPaoIsNotConfigured()
    {
        var item = Item.Create(Guid.NewGuid(), "Sealed item", "Care", new DateOnly(2026, 6, 20));

        var result = item.GetExpirationInfo(Today);

        Assert.Equal(new DateOnly(2026, 6, 20), result.EffectiveExpirationDate);
        Assert.Equal(31, result.DaysRemaining);
        Assert.Equal(ExpirationStatus.Fresh, result.Status);
    }

    [Fact]
    public void MissingExpirationDates_ReturnFreshWithNoDayCount()
    {
        var item = Item.Create(Guid.NewGuid(), "No date", "Other", null);

        var result = item.GetExpirationInfo(Today);

        Assert.Null(result.EffectiveExpirationDate);
        Assert.Null(result.DaysRemaining);
        Assert.Equal(ExpirationStatus.Fresh, result.Status);
    }

    [Theory]
    [InlineData(0, ExpirationStatus.Expired)]
    [InlineData(-1, ExpirationStatus.Expired)]
    [InlineData(7, ExpirationStatus.ExpiringSoon)]
    [InlineData(8, ExpirationStatus.Fresh)]
    public void Status_RespectsExpirationAndWarningBoundaries(int daysRemaining, ExpirationStatus expected)
    {
        var item = Item.Create(Guid.NewGuid(), "Boundary", "Other", Today.AddDays(daysRemaining));

        var result = item.GetExpirationInfo(Today);

        Assert.Equal(expected, result.Status);
        Assert.Equal(daysRemaining, result.DaysRemaining);
    }

    [Fact]
    public void DateOnlyMaximum_IsHandledWithoutOverflowForManufacturerDate()
    {
        var item = Item.Create(Guid.NewGuid(), "Last date", "Other", DateOnly.MaxValue);

        var result = item.GetExpirationInfo(DateOnly.MaxValue);

        Assert.Equal(DateOnly.MaxValue, result.EffectiveExpirationDate);
        Assert.Equal(0, result.DaysRemaining);
        Assert.Equal(ExpirationStatus.Expired, result.Status);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-2)]
    public void Create_RejectsNonPositivePao(int paoDays)
    {
        var exception = Assert.Throws<InvalidInventoryDataException>(() =>
            Item.Create(Guid.NewGuid(), "Invalid PAO", "Care", null, Today, paoDays));

        Assert.Contains("PAO", exception.Message);
    }

    [Fact]
    public void GetExpirationInfo_RejectsNegativeWarningThreshold()
    {
        var item = Item.Create(Guid.NewGuid(), "Threshold", "Other", Today.AddDays(10));

        Assert.Throws<InvalidInventoryDataException>(() => item.GetExpirationInfo(Today, -1));
    }
}
