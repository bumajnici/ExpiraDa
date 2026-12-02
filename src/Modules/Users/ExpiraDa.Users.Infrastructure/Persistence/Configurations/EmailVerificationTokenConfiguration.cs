using ExpiraDa.Users.Domain.Users;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ExpiraDa.Users.Infrastructure.Persistence.Configurations;

/// <summary>Maps email verification records to the Users schema.</summary>
public sealed class EmailVerificationTokenConfiguration : IEntityTypeConfiguration<EmailVerificationToken>
{
    /// <inheritdoc />
    public void Configure(EntityTypeBuilder<EmailVerificationToken> builder)
    {
        builder.ToTable("email_verification_tokens", "users");
        builder.HasKey(token => token.Id);
        builder.Property(token => token.Id).ValueGeneratedNever();
        builder.Property(token => token.CodeHash).HasMaxLength(64).IsRequired();
        builder.Property(token => token.CreatedAtUtc).IsRequired();
        builder.Property(token => token.ExpiresAtUtc).IsRequired();
        builder.Property(token => token.Attempts).IsRequired();
        builder.Property(token => token.MaxAttempts).IsRequired();
        builder.Property(token => token.IsConsumed).IsRequired();
        builder.HasIndex(token => token.UserId).IsUnique().HasDatabaseName("IX_email_verification_tokens_user_id");
        builder.HasOne<User>().WithMany().HasForeignKey(token => token.UserId).OnDelete(DeleteBehavior.Cascade);
    }
}
