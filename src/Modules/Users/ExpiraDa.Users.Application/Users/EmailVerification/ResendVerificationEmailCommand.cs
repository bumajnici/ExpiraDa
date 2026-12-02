using MediatR;
namespace ExpiraDa.Users.Application.Users.EmailVerification;
/// <summary>Requests delivery of a replacement verification token.</summary>
/// <param name="Email">The account email address.</param>
public sealed record ResendVerificationEmailCommand(string Email) : IRequest;
