using ExpiraDa.Shared.Kernel.Domain;

namespace ExpiraDa.Inventory.Domain.Items;

/// <summary>Represents invalid data that violates an Inventory domain rule.</summary>
public sealed class InvalidInventoryDataException : DomainException
{
    /// <summary>Initializes the exception with a validation message.</summary>
    /// <param name="message">A safe explanation of the invalid data.</param>
    public InvalidInventoryDataException(string message) : base(message) { }
}
