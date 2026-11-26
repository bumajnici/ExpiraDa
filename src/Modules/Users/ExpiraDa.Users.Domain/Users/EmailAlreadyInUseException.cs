using ExpiraDa.Shared.Kernel.Domain;

namespace ExpiraDa.Users.Domain.Users;

/// <summary>Represents an attempt to assign an email address already used by another account.</summary>
public sealed class EmailAlreadyInUseException : DomainException
{
    /// <summary>Initializes the exception with a stable, non-sensitive message.</summary>
    public EmailAlreadyInUseException() : base("An account with this email address already exists.") { }
}
