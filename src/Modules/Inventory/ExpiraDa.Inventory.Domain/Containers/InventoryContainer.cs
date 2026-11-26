using ExpiraDa.Inventory.Domain.Items;
using ExpiraDa.Shared.Kernel.Domain;

namespace ExpiraDa.Inventory.Domain.Containers;

/// <summary>Represents a user's named collection of tracked items.</summary>
public sealed class InventoryContainer : AggregateRoot<Guid>
{
    private readonly List<Item> _items = [];
    private InventoryContainer() : base(Guid.Empty) { }

    private InventoryContainer(Guid id, Guid userId, string name, ItemSortOrder defaultSortOrder) : base(id)
    {
        UserId = userId;
        Rename(name);
        UpdateSortOrder(defaultSortOrder);
        CreatedAtUtc = UpdatedAtUtc = DateTimeOffset.UtcNow;
    }

    /// <summary>Gets the owning user identifier.</summary>
    public Guid UserId { get; private set; }
    /// <summary>Gets the container name.</summary>
    public string Name { get; private set; } = string.Empty;
    /// <summary>Gets the preferred item sorting order.</summary>
    public ItemSortOrder DefaultSortOrder { get; private set; }
    /// <summary>Gets the items in this container.</summary>
    public IReadOnlyCollection<Item> Items => _items.AsReadOnly();
    /// <summary>Gets the UTC creation time.</summary>
    public DateTimeOffset CreatedAtUtc { get; private set; }
    /// <summary>Gets the UTC last-update time.</summary>
    public DateTimeOffset UpdatedAtUtc { get; private set; }

    /// <summary>Creates a new container for a user.</summary>
    public static InventoryContainer Create(Guid userId, string name, ItemSortOrder defaultSortOrder = ItemSortOrder.CriticalFirst)
    {
        if (userId == Guid.Empty)
            throw new InvalidInventoryDataException("A container must belong to a valid user.");
        return new InventoryContainer(Guid.NewGuid(), userId, name, defaultSortOrder);
    }

    /// <summary>Renames this container.</summary>
    public void Rename(string newName)
    {
        if (string.IsNullOrWhiteSpace(newName) || newName.Trim().Length > 120)
            throw new InvalidInventoryDataException("Container name must contain between 1 and 120 characters.");
        Name = newName.Trim();
        UpdatedAtUtc = DateTimeOffset.UtcNow;
    }

    /// <summary>Changes the default item sort order.</summary>
    public void UpdateSortOrder(ItemSortOrder sortOrder)
    {
        if (!Enum.IsDefined(sortOrder))
            throw new InvalidInventoryDataException("The selected item sort order is not supported.");
        DefaultSortOrder = sortOrder;
        UpdatedAtUtc = DateTimeOffset.UtcNow;
    }

    /// <summary>Adds an item to this container.</summary>
    public Item AddItem(string name, string category, DateOnly? expirationDate, DateOnly? openedAt = null, int? paoDays = null)
    {
        var item = Item.Create(Id, name, category, expirationDate, openedAt, paoDays);
        _items.Add(item);
        UpdatedAtUtc = DateTimeOffset.UtcNow;
        return item;
    }

    /// <summary>Updates an item owned by this container.</summary>
    public Item UpdateItem(Guid itemId, string name, string category, DateOnly? expirationDate, DateOnly? openedAt, int? paoDays)
    {
        var item = _items.FirstOrDefault(candidate => candidate.Id == itemId)
            ?? throw new InventoryResourceNotFoundException("Item was not found in this container.");
        item.UpdateDetails(name, category, expirationDate, openedAt, paoDays);
        UpdatedAtUtc = DateTimeOffset.UtcNow;
        return item;
    }

    /// <summary>Removes an item owned by this container.</summary>
    public void RemoveItem(Guid itemId)
    {
        var item = _items.FirstOrDefault(candidate => candidate.Id == itemId)
            ?? throw new InventoryResourceNotFoundException("Item was not found in this container.");
        _items.Remove(item);
        UpdatedAtUtc = DateTimeOffset.UtcNow;
    }
}
