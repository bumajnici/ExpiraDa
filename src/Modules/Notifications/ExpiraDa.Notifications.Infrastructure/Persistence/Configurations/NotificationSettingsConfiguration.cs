using ExpiraDa.Notifications.Domain.Notifications;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ExpiraDa.Notifications.Infrastructure.Persistence.Configurations;

/// <summary>Maps per-user notification preferences.</summary>
public sealed class NotificationSettingsConfiguration : IEntityTypeConfiguration<NotificationSettings>
{
    /// <summary>Configures settings columns and unique user ownership.</summary>
    public void Configure(EntityTypeBuilder<NotificationSettings> builder)
    {
        builder.ToTable("settings", "notifications");
        builder.HasKey(settings => settings.Id);
        builder.Property(settings => settings.Id).ValueGeneratedNever();
        builder.Property(settings => settings.UserId).IsRequired();
        builder.Property(settings => settings.WebPushEnabled).IsRequired();
        builder.Property(settings => settings.EmailEnabled).IsRequired();
        builder.Property(settings => settings.FirstWarningDaysBefore).IsRequired();
        builder.Property(settings => settings.RepeatExpiredIntervalDays).IsRequired();
        builder.HasIndex(settings => settings.UserId).IsUnique().HasDatabaseName("IX_notifications_settings_user_id");
    }
}
