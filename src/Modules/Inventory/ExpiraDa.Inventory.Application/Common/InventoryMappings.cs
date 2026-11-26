using ExpiraDa.Inventory.Application.Contracts;
using ExpiraDa.Inventory.Domain.Containers;
using ExpiraDa.Inventory.Domain.Items;

namespace ExpiraDa.Inventory.Application.Common;

/// <summary>Maps Inventory domain objects to public application DTOs.</summary>
public static class InventoryMappings
{
    /// <summary>Creates an item DTO evaluated for the supplied date.</summary>
    public static ItemDto ToDto(Item item, DateOnly today)
    {
        var expiration = item.GetExpirationInfo(today);
        return new ItemDto(item.Id, item.ContainerId, item.Name, item.Category, item.ExpirationDate, item.OpenedAt,
            item.PeriodAfterOpeningDays, expiration.EffectiveExpirationDate, expiration.DaysRemaining, expiration.Status);
    }

    /// <summary>Creates a container summary evaluated for the supplied date.</summary>
    public static ContainerSummaryDto ToSummary(InventoryContainer container, DateOnly today)
    {
        var states = container.Items.Select(item => item.GetExpirationInfo(today).Status).ToArray();
        var worst = states.Contains(ExpirationStatus.Expired) ? ExpirationStatus.Expired
            : states.Contains(ExpirationStatus.ExpiringSoon) ? ExpirationStatus.ExpiringSoon : ExpirationStatus.Fresh;
        return new ContainerSummaryDto(container.Id, container.Name, container.DefaultSortOrder, states.Length,
            states.Count(status => status == ExpirationStatus.Fresh),
            states.Count(status => status == ExpirationStatus.ExpiringSoon),
            states.Count(status => status == ExpirationStatus.Expired), worst);
    }

    /// <summary>Orders item sequences by the requested rule.</summary>
    public static IEnumerable<Item> SortItems(IEnumerable<Item> items, ItemSortOrder sortOrder, DateOnly today) => sortOrder switch
    {
        ItemSortOrder.Name => items.OrderBy(item => item.Name, StringComparer.OrdinalIgnoreCase),
        ItemSortOrder.ExpirationDate => items.OrderBy(item => item.GetExpirationInfo(today).EffectiveExpirationDate is null)
            .ThenBy(item => item.GetExpirationInfo(today).EffectiveExpirationDate),
        _ => items.OrderByDescending(item => item.GetExpirationInfo(today).Status)
            .ThenBy(item => item.GetExpirationInfo(today).EffectiveExpirationDate is null)
            .ThenBy(item => item.GetExpirationInfo(today).EffectiveExpirationDate)
    };
}
