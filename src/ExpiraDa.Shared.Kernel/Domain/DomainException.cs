namespace ExpiraDa.Shared.Kernel.Domain;

/// <summary>Represents an error caused by a violated domain rule.</summary>
public abstract class DomainException : Exception
{
    /// <summary>Initializes a domain exception with a message.</summary>
    /// <param name="message">The error message.</param>
    protected DomainException(string message) : base(message) { }

    /// <summary>Initializes a domain exception with a message and inner exception.</summary>
    /// <param name="message">The error message.</param>
    /// <param name="innerException">The exception that caused this error.</param>
    protected DomainException(string message, Exception innerException) : base(message, innerException) { }
}
