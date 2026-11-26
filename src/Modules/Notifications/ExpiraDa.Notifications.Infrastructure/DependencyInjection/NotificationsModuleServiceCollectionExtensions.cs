using ExpiraDa.Notifications.Application;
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
        services.AddMediatR(options => options.RegisterServicesFromAssembly(typeof(NotificationsApplicationMarker).Assembly));
        return services;
    }
}
