using Microsoft.EntityFrameworkCore;
using ExpiraDa.Users.Domain.Users;
using ExpiraDa.Users.Infrastructure.Persistence.Configurations;

namespace ExpiraDa.Users.Infrastructure.Persistence;

/// <summary>Provides the Users module's isolated EF Core persistence boundary.</summary>
public sealed class UsersDbContext : DbContext
{
    /// <summary>Initializes the Users module database context.</summary>
    /// <param name="options">The configured context options.</param>
    public UsersDbContext(DbContextOptions<UsersDbContext> options) : base(options) { }

    /// <summary>Gets the user accounts stored by this module.</summary>
    public DbSet<User> Users => Set<User>();
    /// <summary>Gets email verification code records.</summary>
    public DbSet<EmailVerificationToken> EmailVerificationTokens => Set<EmailVerificationToken>();

    /// <inheritdoc />
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.HasDefaultSchema("users");
        modelBuilder.ApplyConfiguration(new UserConfiguration());
        modelBuilder.ApplyConfiguration(new EmailVerificationTokenConfiguration());
        base.OnModelCreating(modelBuilder);
    }
}
