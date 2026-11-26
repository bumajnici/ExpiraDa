using ExpiraDa.Shared.Kernel.Domain;

namespace ExpiraDa.Users.Domain.Users;

/// <summary>Represents invalid data that violates a Users domain rule.</summary>
public sealed class InvalidUserDataException : DomainException
{
    /// <summary>Initializes the exception with a domain validation message.</summary>
    /// <param name="message">A safe explanation of the invalid value.</param>
    public InvalidUserDataException(string message) : base(message) { }
}
