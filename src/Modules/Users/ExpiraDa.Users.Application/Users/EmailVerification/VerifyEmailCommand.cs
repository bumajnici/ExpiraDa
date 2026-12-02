using MediatR;
namespace ExpiraDa.Users.Application.Users.EmailVerification;
/// <summary>Confirms a user's address with its one-time code.</summary>
/// <param name="Email">The account email address.</param>
/// <param name="Code">The one-time code delivered to that address.</param>
public sealed record VerifyEmailCommand(string Email, string Code) : IRequest;
