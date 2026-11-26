namespace ExpiraDa.Users.Application.Exceptions;

/// <summary>Represents a user profile that could not be found.</summary>
public sealed class UserNotFoundException : Exception
{
    /// <summary>Initializes the exception for a missing user identifier.</summary>
    /// <param name="userId">The missing user's identifier.</param>
    public UserNotFoundException(Guid userId) : base($"User '{userId}' was not found.") { }
}
