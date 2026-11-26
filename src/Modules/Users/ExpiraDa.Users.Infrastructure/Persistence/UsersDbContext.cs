using Microsoft.EntityFrameworkCore;

namespace ExpiraDa.Users.Infrastructure.Persistence;

/// <summary>Provides the Users module's isolated EF Core persistence boundary.</summary>
public sealed class UsersDbContext : DbContext
{
    /// <summary>Initializes the Users module database context.</summary>
    /// <param name="options">The configured context options.</param>
    public UsersDbContext(DbContextOptions<UsersDbContext> options) : base(options) { }
}
