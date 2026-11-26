using ExpiraDa.Shared.Kernel.Domain;

namespace ExpiraDa.Notifications.Domain.Notifications;

/// <summary>Represents data that violates a Notifications domain invariant.</summary>
public sealed class InvalidNotificationDataException : DomainException
{
    /// <summary>Initializes the exception with a safe validation message.</summary>
    /// <param name="message">The validation message.</param>
    public InvalidNotificationDataException(string message) : base(message) { }
}
