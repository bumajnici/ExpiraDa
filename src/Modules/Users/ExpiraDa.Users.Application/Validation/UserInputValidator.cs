using System.ComponentModel.DataAnnotations;
using ExpiraDa.Users.Domain.Users;

namespace ExpiraDa.Users.Application.Validation;

/// <summary>Validates user input at application boundaries.</summary>
internal static class UserInputValidator
{
    internal const int MinimumPasswordLength = 8;

    internal static void ValidateEmail(string email)
    {
        if (string.IsNullOrWhiteSpace(email) || !new EmailAddressAttribute().IsValid(email.Trim()))
        {
            throw new ValidationException("A valid email address is required.");
        }
    }

    internal static void ValidatePassword(string password)
    {
        if (string.IsNullOrEmpty(password) || password.Length < MinimumPasswordLength)
        {
            throw new ValidationException($"Password must contain at least {MinimumPasswordLength} characters.");
        }
    }

    internal static string NormalizeEmail(string email)
    {
        try
        {
            return User.NormalizeEmail(email);
        }
        catch (InvalidUserDataException exception)
        {
            throw new ValidationException(exception.Message);
        }
    }
}
