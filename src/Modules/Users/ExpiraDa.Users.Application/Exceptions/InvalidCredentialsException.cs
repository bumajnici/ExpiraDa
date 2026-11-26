namespace ExpiraDa.Users.Application.Exceptions;

/// <summary>Represents invalid sign-in credentials without disclosing which value failed.</summary>
public sealed class InvalidCredentialsException : Exception
{
    /// <summary>Initializes the exception with a generic sign-in message.</summary>
    public InvalidCredentialsException() : base("The supplied credentials are invalid.") { }
}
