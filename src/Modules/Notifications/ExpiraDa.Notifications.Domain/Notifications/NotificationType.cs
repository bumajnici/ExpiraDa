namespace ExpiraDa.Notifications.Domain.Notifications;

/// <summary>Identifies why a notification was created.</summary>
public enum NotificationType
{
    /// <summary>An item was added with a period after opening.</summary>
    ItemAddedWithPao,
    /// <summary>An item is approaching its effective expiration date.</summary>
    ExpiringSoon,
    /// <summary>An item is past its effective expiration date.</summary>
    Expired,
    /// <summary>A test notification requested by a user.</summary>
    Test
}
