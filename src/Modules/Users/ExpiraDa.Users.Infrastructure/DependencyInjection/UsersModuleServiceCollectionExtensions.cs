using ExpiraDa.Users.Application;
using ExpiraDa.Users.Infrastructure.Persistence;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace ExpiraDa.Users.Infrastructure.DependencyInjection;

/// <summary>Registers services owned by the Users module.</summary>
public static class UsersModuleServiceCollectionExtensions
{
    /// <summary>Adds Users module services and its isolated PostgreSQL context.</summary>
    /// <param name="services">The application service collection.</param>
    /// <param name="configuration">The application configuration.</param>
    /// <returns>The same service collection for chaining.</returns>
    /// <exception cref="InvalidOperationException">The default database connection string is missing.</exception>
    public static IServiceCollection AddUsersModule(this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("DefaultConnection")
            ?? throw new InvalidOperationException("Connection string 'DefaultConnection' is not configured.");

        services.AddDbContext<UsersDbContext>(options => options.UseNpgsql(connectionString));
        services.AddMediatR(options => options.RegisterServicesFromAssembly(typeof(UsersApplicationMarker).Assembly));
        return services;
    }
}
