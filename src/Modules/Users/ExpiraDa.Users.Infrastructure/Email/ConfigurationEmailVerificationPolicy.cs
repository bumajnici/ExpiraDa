using ExpiraDa.Users.Application.Abstractions;
using Microsoft.Extensions.Configuration;

namespace ExpiraDa.Users.Infrastructure.Email;

/// <summary>Reads the email verification requirement from application configuration.</summary>
public sealed class ConfigurationEmailVerificationPolicy(IConfiguration configuration) : IEmailVerificationPolicy
{
    /// <inheritdoc />
    public bool IsRequired => bool.TryParse(configuration["Authentication:RequireEmailVerification"], out var isRequired) ? isRequired : true;
}
