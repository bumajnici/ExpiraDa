using ExpiraDa.Shared.Kernel.Domain;

namespace ExpiraDa.Inventory.Domain.Containers;

/// <summary>Represents a requested Inventory container or item that does not exist for its owner.</summary>
public sealed class InventoryResourceNotFoundException : DomainException
{
    /// <summary>Initializes the exception with a safe not-found message.</summary>
    /// <param name="message">A user-safe explanation of the missing resource.</param>
    public InventoryResourceNotFoundException(string message) : base(message) { }
}
