using ExpiraDa.Shared.Kernel.Contracts;
using ExpiraDa.Users.Domain.Users;

namespace ExpiraDa.Users.Infrastructure.Integration;

/// <summary>Exposes only a user's current email address to other modules.</summary>
public sealed class UserEmailAddressProvider(IUserRepository users) : IUserEmailAddressProvider
{
    /// <inheritdoc />
    public async Task<string?> GetEmailAddressAsync(Guid userId, CancellationToken cancellationToken = default) =>
        (await users.GetByIdAsync(userId, cancellationToken))?.Email;
}
