using MediatR;

namespace ExpiraDa.Users.Application.Users.Password;

/// <summary>Requests a password change for the authenticated user.</summary>
public sealed record ChangePasswordCommand(Guid UserId, string CurrentPassword, string NewPassword, string ConfirmNewPassword) : IRequest<Unit>;
