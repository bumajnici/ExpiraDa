using System.Security.Claims;
using ExpiraDa.Notifications.Application.Contracts;
using ExpiraDa.Notifications.Application.History;
using ExpiraDa.Notifications.Application.Monitoring;
using ExpiraDa.Notifications.Application.Notifications;
using ExpiraDa.Notifications.Application.Settings;
using ExpiraDa.Notifications.Domain.Notifications;
using ExpiraDa.Notifications.Infrastructure.Delivery;
using ExpiraDa.WebApi.Contracts;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;

namespace ExpiraDa.WebApi.Controllers;

/// <summary>Provides authenticated notification preferences, history, and monitoring endpoints.</summary>
[ApiController]
[Authorize]
[Route("api/notifications")]
public sealed class NotificationsController : ControllerBase
{
    private readonly ISender _sender;
    private readonly IOptions<VapidOptions> _vapidOptions;
    /// <summary>Initializes the controller.</summary>
    /// <param name="sender">The MediatR request dispatcher.</param>
    /// <param name="vapidOptions">The application server's VAPID configuration.</param>
    public NotificationsController(ISender sender, IOptions<VapidOptions> vapidOptions)
    {
        _sender = sender;
        _vapidOptions = vapidOptions;
    }

    /// <summary>Returns the public application server key required to subscribe this browser.</summary>
    [AllowAnonymous]
    [HttpGet("push/vapid-public-key")]
    [ProducesResponseType(typeof(VapidPublicKeyResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status503ServiceUnavailable)]
    public ActionResult<VapidPublicKeyResponse> GetVapidPublicKey()
    {
        var settings = _vapidOptions.Value;
        if (!settings.IsConfigured)
            throw new VapidConfigurationException("Web Push is not configured. Set VAPID_PUBLIC_KEY, VAPID_PRIVATE_KEY and VAPID_SUBJECT.");
        return Ok(new VapidPublicKeyResponse(settings.PublicKey));
    }

    /// <summary>Saves or refreshes a push subscription for the current user.</summary>
    [HttpPost("push/subscriptions")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    public async Task<IActionResult> SavePushSubscription(SavePushSubscriptionRequest request, CancellationToken cancellationToken)
    {
        await _sender.Send(new SavePushSubscriptionCommand(GetUserId(), request.Endpoint, request.Keys.P256dh, request.Keys.Auth), cancellationToken);
        return NoContent();
    }

    /// <summary>Removes the current user's push subscription for one browser endpoint.</summary>
    [HttpDelete("push/subscriptions")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> DeletePushSubscription([FromQuery] string endpoint, CancellationToken cancellationToken)
    {
        await _sender.Send(new DeletePushSubscriptionCommand(GetUserId(), endpoint), cancellationToken);
        return NoContent();
    }

    /// <summary>Gets or creates default notification settings.</summary>
    /// <param name="cancellationToken">A token that cancels the request.</param>
    [HttpGet("settings")]
    [ProducesResponseType(typeof(NotificationSettingsDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<NotificationSettingsDto>> GetSettings(CancellationToken cancellationToken) =>
        Ok(await _sender.Send(new GetNotificationSettingsQuery(GetUserId()), cancellationToken));

    /// <summary>Updates notification channels and reminder intervals.</summary>
    /// <param name="request">The desired channel and reminder settings.</param>
    /// <param name="cancellationToken">A token that cancels the request.</param>
    [HttpPut("settings")]
    [ProducesResponseType(typeof(NotificationSettingsDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<NotificationSettingsDto>> UpdateSettings(UpdateNotificationSettingsRequest request, CancellationToken cancellationToken) =>
        Ok(await _sender.Send(new UpdateNotificationSettingsCommand(GetUserId(), request.WebPushEnabled, request.EmailEnabled,
            request.FirstWarningDaysBefore, request.RepeatExpiredIntervalDays), cancellationToken));

    /// <summary>Creates and simulates delivery of a test notification.</summary>
    /// <param name="cancellationToken">A token that cancels the request.</param>
    [HttpPost("test")]
    [ProducesResponseType(typeof(NotificationLogDto), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<NotificationLogDto>> SendTest(CancellationToken cancellationToken)
    {
        var result = await _sender.Send(new SendTestNotificationCommand(GetUserId()), cancellationToken);
        return StatusCode(StatusCodes.Status201Created, result);
    }

    /// <summary>Gets recent notification history for the current user.</summary>
    /// <param name="unreadOnly">Whether to include unread entries only.</param>
    /// <param name="take">Maximum number of records, from 1 through 200.</param>
    /// <param name="cancellationToken">A token that cancels the request.</param>
    [HttpGet("history")]
    [ProducesResponseType(typeof(IReadOnlyList<NotificationLogDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<IReadOnlyList<NotificationLogDto>>> GetHistory([FromQuery] bool unreadOnly = false,
        [FromQuery] int take = 50, CancellationToken cancellationToken = default) =>
        Ok(await _sender.Send(new GetNotificationHistoryQuery(GetUserId(), unreadOnly, take), cancellationToken));

    /// <summary>Marks a notification as read for its owner.</summary>
    /// <param name="id">The notification identifier.</param>
    /// <param name="cancellationToken">A token that cancels the request.</param>
    [HttpPost("{id:guid}/read")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> MarkRead(Guid id, CancellationToken cancellationToken)
    {
        await _sender.Send(new MarkNotificationAsReadCommand(GetUserId(), id), cancellationToken);
        return NoContent();
    }

    /// <summary>Runs expiration and PAO checks for the authenticated user.</summary>
    /// <param name="cancellationToken">A token that cancels the request.</param>
    [HttpPost("check-now")]
    [ProducesResponseType(typeof(int), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<int>> CheckNow(CancellationToken cancellationToken) =>
        Ok(await _sender.Send(new RunExpirationCheckCommand(GetUserId()), cancellationToken));

    private Guid GetUserId()
    {
        var value = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? User.FindFirstValue("sub");
        return Guid.TryParse(value, out var userId) ? userId : throw new UnauthorizedAccessException("The access token does not contain a valid user identifier.");
    }
}
