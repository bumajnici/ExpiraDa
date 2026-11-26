namespace ExpiraDa.Notifications.Application.Exceptions;

/// <summary>Represents a notification resource that is absent or not owned by the caller.</summary>
public sealed class NotificationResourceNotFoundException : Exception
{
    /// <summary>Initializes the not-found exception.</summary>
    /// <param name="message">A safe explanation of the missing resource.</param>
    public NotificationResourceNotFoundException(string message) : base(message) { }
}
