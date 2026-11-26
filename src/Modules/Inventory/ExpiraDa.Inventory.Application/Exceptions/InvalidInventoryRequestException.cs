namespace ExpiraDa.Inventory.Application.Exceptions;

/// <summary>Represents a malformed or unsupported Inventory request.</summary>
public sealed class InvalidInventoryRequestException : Exception
{
    /// <summary>Initializes the exception with a request validation message.</summary>
    /// <param name="message">A safe explanation of the invalid request.</param>
    public InvalidInventoryRequestException(string message) : base(message) { }
}
