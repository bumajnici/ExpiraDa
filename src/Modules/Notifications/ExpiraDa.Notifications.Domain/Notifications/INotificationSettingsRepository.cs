namespace ExpiraDa.Notifications.Domain.Notifications;

/// <summary>Defines persistence operations for user notification preferences.</summary>
public interface INotificationSettingsRepository
{
    /// <summary>Gets settings for a user.</summary>
    Task<NotificationSettings?> GetByUserIdAsync(Guid userId, CancellationToken cancellationToken);
    /// <summary>Gets all stored user settings for background processing.</summary>
    Task<IReadOnlyList<NotificationSettings>> GetAllAsync(CancellationToken cancellationToken);
    /// <summary>Adds settings.</summary>
    void Add(NotificationSettings settings);
    /// <summary>Marks settings as modified.</summary>
    void Update(NotificationSettings settings);
}
