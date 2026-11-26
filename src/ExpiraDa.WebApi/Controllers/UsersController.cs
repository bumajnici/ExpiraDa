using System.Security.Claims;
using ExpiraDa.Users.Application.Contracts;
using ExpiraDa.Users.Application.Users.Password;
using ExpiraDa.Users.Application.Users.Profile;
using ExpiraDa.WebApi.Contracts;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ExpiraDa.WebApi.Controllers;

/// <summary>Provides profile and password endpoints for the authenticated user.</summary>
[ApiController]
[Authorize]
[Route("api/users/me")]
public sealed class UsersController : ControllerBase
{
    private readonly ISender _sender;

    /// <summary>Initializes the current-user controller.</summary>
    /// <param name="sender">The MediatR request dispatcher.</param>
    public UsersController(ISender sender) => _sender = sender;

    /// <summary>Returns the authenticated user's profile.</summary>
    /// <param name="cancellationToken">A token that cancels the request.</param>
    /// <returns>The authenticated user's public profile.</returns>
    [HttpGet]
    [ProducesResponseType(typeof(UserProfileDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<UserProfileDto>> GetProfile(CancellationToken cancellationToken)
    {
        var profile = await _sender.Send(new GetCurrentUserProfileQuery(GetUserId()), cancellationToken);
        return Ok(profile);
    }

    /// <summary>Updates one or both profile fields for the authenticated user.</summary>
    /// <param name="request">The optional profile fields to change.</param>
    /// <param name="cancellationToken">A token that cancels the request.</param>
    /// <returns>The updated public profile.</returns>
    [HttpPut]
    [ProducesResponseType(typeof(UserProfileDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    public async Task<ActionResult<UserProfileDto>> UpdateProfile(UpdateUserProfileRequest request, CancellationToken cancellationToken)
    {
        var profile = await _sender.Send(new UpdateUserProfileCommand(GetUserId(), request.DisplayName, request.Email), cancellationToken);
        return Ok(profile);
    }

    /// <summary>Changes the authenticated user's password.</summary>
    /// <param name="request">The current password and confirmed replacement.</param>
    /// <param name="cancellationToken">A token that cancels the request.</param>
    /// <returns>No content after a successful password change.</returns>
    [HttpPut("password")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> ChangePassword(ChangePasswordRequest request, CancellationToken cancellationToken)
    {
        await _sender.Send(
            new ChangePasswordCommand(GetUserId(), request.CurrentPassword, request.NewPassword, request.ConfirmNewPassword),
            cancellationToken);
        return NoContent();
    }

    private Guid GetUserId()
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? User.FindFirstValue("sub");
        return Guid.TryParse(userId, out var parsedId) ? parsedId : throw new UnauthorizedAccessException("The access token does not contain a valid user identifier.");
    }
}
