using ExpiraDa.Users.Application.Contracts;
using ExpiraDa.Users.Application.Users.Login;
using ExpiraDa.Users.Application.Users.Registration;
using ExpiraDa.WebApi.Contracts;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using ExpiraDa.Users.Application.Users.EmailVerification;

namespace ExpiraDa.WebApi.Controllers;

/// <summary>Provides user registration and sign-in endpoints.</summary>
[ApiController]
[Route("api/auth")]
public sealed class AuthController : ControllerBase
{
    private readonly ISender _sender;

    /// <summary>Initializes the authentication controller.</summary>
    /// <param name="sender">The MediatR request dispatcher.</param>
    public AuthController(ISender sender) => _sender = sender;

    /// <summary>Registers a user and returns a bearer access token.</summary>
    /// <param name="request">The registration profile and confirmed password.</param>
    /// <param name="cancellationToken">A token that cancels the request.</param>
    /// <returns>The new user's profile and access token.</returns>
    [HttpPost("register")]
    [EnableRateLimiting("auth-register")]
    [ProducesResponseType(typeof(AuthResponseDto), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    public async Task<ActionResult<AuthResponseDto>> Register(RegisterUserRequest request, CancellationToken cancellationToken)
    {
        var response = await _sender.Send(
            new RegisterUserCommand(request.DisplayName, request.Email, request.Password, request.ConfirmPassword),
            cancellationToken);
        return StatusCode(StatusCodes.Status201Created, response);
    }

    /// <summary>Authenticates a user and returns a bearer access token.</summary>
    /// <param name="request">The sign-in email and password.</param>
    /// <param name="cancellationToken">A token that cancels the request.</param>
    /// <returns>The authenticated user's profile and access token.</returns>
    [HttpPost("login")]
    [EnableRateLimiting("auth-login")]
    [ProducesResponseType(typeof(AuthResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<AuthResponseDto>> Login(LoginUserRequest request, CancellationToken cancellationToken)
    {
        var response = await _sender.Send(new LoginUserCommand(request.Email, request.Password), cancellationToken);
        return Ok(response);
    }

    /// <summary>Confirms the email address using the code delivered by SMTP.</summary>
    [HttpPost("verify-email")]
    [EnableRateLimiting("auth-email-verification")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> VerifyEmail(VerifyEmailRequest request, CancellationToken cancellationToken)
    {
        await _sender.Send(new VerifyEmailCommand(request.Email, request.Code), cancellationToken);
        return NoContent();
    }

    /// <summary>Requests a new verification email for an unverified account.</summary>
    [HttpPost("resend-verification")]
    [EnableRateLimiting("auth-email-verification")]
    [ProducesResponseType(StatusCodes.Status202Accepted)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status429TooManyRequests)]
    public async Task<IActionResult> ResendVerification(ResendVerificationEmailRequest request, CancellationToken cancellationToken)
    {
        await _sender.Send(new ResendVerificationEmailCommand(request.Email), cancellationToken);
        return Accepted();
    }
}
