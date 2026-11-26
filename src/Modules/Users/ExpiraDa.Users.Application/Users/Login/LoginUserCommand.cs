using ExpiraDa.Users.Application.Contracts;
using MediatR;

namespace ExpiraDa.Users.Application.Users.Login;

/// <summary>Requests authentication with an email address and password.</summary>
public sealed record LoginUserCommand(string Email, string Password) : IRequest<AuthResponseDto>;
