using ExpiraDa.Notifications.Application;
using ExpiraDa.Notifications.Application.Abstractions;
using ExpiraDa.Notifications.Domain.Notifications;
using ExpiraDa.Notifications.Infrastructure.Delivery;
using ExpiraDa.Notifications.Infrastructure.Persistence;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace ExpiraDa.Notifications.Infrastructure.DependencyInjection;

/// <summary>Registers services owned by the Notifications module.</summary>
public static class NotificationsModuleServiceCollectionExtensions
{
    /// <summary>Adds Notifications module services and its isolated PostgreSQL context.</summary>
    /// <param name="services">The application service collection.</param>
    /// <param name="configuration">The application configuration.</param>
    /// <returns>The same service collection for chaining.</returns>
    /// <exception cref="InvalidOperationException">The default database connection string is missing.</exception>
    public static IServiceCollection AddNotificationsModule(this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("DefaultConnection")
            ?? throw new InvalidOperationException("Connection string 'DefaultConnection' is not configured.");

        services.AddDbContext<NotificationsDbContext>(options => options.UseNpgsql(connectionString));
        services.AddScoped<INotificationSettingsRepository, NotificationSettingsRepository>();
        services.AddScoped<INotificationLogRepository, NotificationLogRepository>();
        services.AddScoped<INotificationsUnitOfWork, NotificationsUnitOfWork>();
        services.AddScoped<IBrowserPushSubscriptionRepository, BrowserPushSubscriptionRepository>();
        services.AddScoped<INotificationPushSender, WebPushNotificationSender>();
        services.AddScoped<EmailNotificationDeliveryService>();
        services.AddScoped<INotificationDeliveryService, NotificationDeliveryService>();
        services.Configure<VapidOptions>(configuration.GetSection(VapidOptions.SectionName));
        services.AddSingleton<WebPush.WebPushClient>();
        services.Configure<ExpirationCheckOptions>(configuration.GetSection(ExpirationCheckOptions.SectionName));
        services.AddHostedService<ExpirationCheckBackgroundService>();
        services.AddMediatR(options => options.RegisterServicesFromAssembly(typeof(NotificationsApplicationMarker).Assembly));
        return services;
    }

    /// <summary>Applies pending Notifications module migrations.</summary>
    /// <param name="services">The application service provider.</param>
    /// <param name="cancellationToken">A token that cancels the operation.</param>
    public static async Task MigrateNotificationsDatabaseAsync(this IServiceProvider services, CancellationToken cancellationToken = default)
    {
        await using var scope = services.CreateAsyncScope();
        var dbContext = scope.ServiceProvider.GetRequiredService<NotificationsDbContext>();
        await dbContext.Database.MigrateAsync(cancellationToken);
    }
}
