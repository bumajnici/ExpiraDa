using ExpiraDa.Users.Application.Contracts;
using MediatR;

namespace ExpiraDa.Users.Application.Users.Registration;

/// <summary>Requests creation of a user account and returns its access token.</summary>
public sealed record RegisterUserCommand(string DisplayName, string Email, string Password, string ConfirmPassword) : IRequest<AuthResponseDto>;
