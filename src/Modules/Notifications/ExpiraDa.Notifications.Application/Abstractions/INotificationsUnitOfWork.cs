namespace ExpiraDa.Notifications.Application.Abstractions;

/// <summary>Defines a commit boundary for Notifications module changes.</summary>
public interface INotificationsUnitOfWork
{
    /// <summary>Persists pending notification settings and history changes.</summary>
    Task SaveChangesAsync(CancellationToken cancellationToken);
}
