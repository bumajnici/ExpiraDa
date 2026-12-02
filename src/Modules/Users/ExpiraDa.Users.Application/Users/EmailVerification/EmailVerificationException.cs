namespace ExpiraDa.Users.Application.Users.EmailVerification;
/// <summary>Represents an invalid or throttled email verification request.</summary>
public sealed class EmailVerificationException(string message) : Exception(message);
