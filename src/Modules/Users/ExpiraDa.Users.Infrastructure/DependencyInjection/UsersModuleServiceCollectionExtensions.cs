using ExpiraDa.Users.Application;
using ExpiraDa.Users.Application.Abstractions;
using ExpiraDa.Users.Domain.Users;
using ExpiraDa.Users.Infrastructure.Persistence;
using ExpiraDa.Users.Infrastructure.Security;
using ExpiraDa.Users.Infrastructure.Email;
using ExpiraDa.Users.Infrastructure.Integration;
using ExpiraDa.Shared.Kernel.Contracts;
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
        services.AddScoped<IUserRepository, UserRepository>();
        services.AddScoped<IUserEmailAddressProvider, UserEmailAddressProvider>();
        services.AddScoped<IEmailVerificationTokenRepository>(provider => (UserRepository)provider.GetRequiredService<IUserRepository>());
        services.AddScoped<IUsersUnitOfWork, UsersUnitOfWork>();
        services.AddSingleton<IPasswordHasher, PasswordHasher>();
        services.AddSingleton<IJwtTokenGenerator, JwtTokenGenerator>();
        services.Configure<SmtpOptions>(configuration.GetSection(SmtpOptions.SectionName));
        services.AddSingleton<IEmailVerificationPolicy, ConfigurationEmailVerificationPolicy>();
        services.AddScoped<IEmailSender, SmtpEmailSender>();
        services.AddMediatR(options => options.RegisterServicesFromAssembly(typeof(UsersApplicationMarker).Assembly));
        return services;
    }

    /// <summary>Applies pending Users module migrations inside a scoped context.</summary>
    /// <param name="services">The application service provider.</param>
    /// <param name="cancellationToken">A token that cancels the operation.</param>
    public static async Task MigrateUsersDatabaseAsync(this IServiceProvider services, CancellationToken cancellationToken = default)
    {
        await using var scope = services.CreateAsyncScope();
        var dbContext = scope.ServiceProvider.GetRequiredService<UsersDbContext>();
        await dbContext.Database.MigrateAsync(cancellationToken);
    }
}
