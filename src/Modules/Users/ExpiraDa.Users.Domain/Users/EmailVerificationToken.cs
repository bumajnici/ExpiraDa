namespace ExpiraDa.Users.Domain.Users;

/// <summary>Short-lived verification code record. Only its SHA-256 hash is persisted.</summary>
public sealed class EmailVerificationToken
{
    /// <summary>The maximum number of incorrect codes allowed.</summary>
    public const int MaximumAttempts = 5;
    private EmailVerificationToken() { }

    /// <summary>Gets this verification record's identifier.</summary>
    public Guid Id { get; private set; }
    /// <summary>Gets the associated user identifier.</summary>
    public Guid UserId { get; private set; }
    /// <summary>Gets the SHA-256 hash of the one-time code.</summary>
    public string CodeHash { get; private set; } = string.Empty;
    /// <summary>Gets when the current code was issued.</summary>
    public DateTimeOffset CreatedAtUtc { get; private set; }
    /// <summary>Gets when the current code expires.</summary>
    public DateTimeOffset ExpiresAtUtc { get; private set; }
    /// <summary>Gets the number of incorrect attempts.</summary>
    public int Attempts { get; private set; }
    /// <summary>Gets the maximum allowed attempts.</summary>
    public int MaxAttempts { get; private set; }
    /// <summary>Gets whether the code has already been used.</summary>
    public bool IsConsumed { get; private set; }

    /// <summary>Creates a code record without storing the plaintext secret.</summary>
    public static EmailVerificationToken Create(Guid userId, string codeHash, DateTimeOffset nowUtc, TimeSpan ttl)
    {
        if (userId == Guid.Empty || string.IsNullOrWhiteSpace(codeHash) || ttl <= TimeSpan.Zero)
            throw new ArgumentException("A user, code hash, and positive TTL are required.");
        var now = nowUtc.ToUniversalTime();
        return new EmailVerificationToken
        {
            Id = Guid.NewGuid(), UserId = userId, CodeHash = codeHash,
            CreatedAtUtc = now, ExpiresAtUtc = now.Add(ttl), MaxAttempts = MaximumAttempts
        };
    }

    /// <summary>Checks expiry, attempt limit, and consumption state.</summary>
    public bool IsValidAt(DateTimeOffset nowUtc) => !IsConsumed && Attempts < MaxAttempts && nowUtc < ExpiresAtUtc;

    /// <summary>Records one incorrect verification attempt.</summary>
    public void RecordFailedAttempt()
    {
        if (Attempts < MaxAttempts) Attempts++;
    }

    /// <summary>Marks the current code as consumed.</summary>
    public void Consume() => IsConsumed = true;

    /// <summary>Rotates the code and resets its expiry and attempt count.</summary>
    public void ReplaceCode(string codeHash, DateTimeOffset nowUtc, TimeSpan ttl)
    {
        if (string.IsNullOrWhiteSpace(codeHash) || ttl <= TimeSpan.Zero) throw new ArgumentException("A code hash and positive TTL are required.");
        CodeHash = codeHash;
        CreatedAtUtc = nowUtc.ToUniversalTime();
        ExpiresAtUtc = CreatedAtUtc.Add(ttl);
        Attempts = 0;
        IsConsumed = false;
    }
}
