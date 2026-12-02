using System.ComponentModel.DataAnnotations;
using ExpiraDa.Shared.Kernel.Domain;
using ExpiraDa.Inventory.Application.Exceptions;
using ExpiraDa.Inventory.Domain.Containers;
using ExpiraDa.Inventory.Domain.Items;
using ExpiraDa.Notifications.Application.Exceptions;
using ExpiraDa.Notifications.Domain.Notifications;
using ExpiraDa.Users.Application.Exceptions;
using ExpiraDa.Users.Domain.Users;
using ExpiraDa.Users.Application.Users.EmailVerification;
using ExpiraDa.Users.Infrastructure.Email;
using ExpiraDa.Notifications.Infrastructure.Delivery;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;

namespace ExpiraDa.WebApi.Infrastructure;

/// <summary>Converts expected application errors into JSON ProblemDetails responses.</summary>
public sealed class GlobalExceptionHandler : IExceptionHandler
{
    private readonly ILogger<GlobalExceptionHandler> _logger;

    /// <summary>Initializes the exception handler.</summary>
    /// <param name="logger">The handler logger.</param>
    public GlobalExceptionHandler(ILogger<GlobalExceptionHandler> logger) => _logger = logger;

    /// <summary>Writes a stable HTTP error response for an unhandled exception.</summary>
    /// <param name="httpContext">The current HTTP request context.</param>
    /// <param name="exception">The exception to translate.</param>
    /// <param name="cancellationToken">A token that cancels the response write.</param>
    /// <returns>True when a response was written.</returns>
    public async ValueTask<bool> TryHandleAsync(HttpContext httpContext, Exception exception, CancellationToken cancellationToken)
    {
        var (status, title, detail) = exception switch
        {
            SmtpConfigurationException or SmtpDeliveryException => (StatusCodes.Status503ServiceUnavailable, "Email delivery unavailable", exception.Message),
            VapidConfigurationException => (StatusCodes.Status503ServiceUnavailable, "Web Push unavailable", exception.Message),
            PushSubscriptionAlreadyClaimedException => (StatusCodes.Status409Conflict, "Conflict", exception.Message),
            EmailVerificationException when exception.Message.StartsWith("Please wait", StringComparison.Ordinal) => (StatusCodes.Status429TooManyRequests, "Too many requests", exception.Message),
            EmailVerificationException => (StatusCodes.Status400BadRequest, "Email verification failed", exception.Message),
            ValidationException or InvalidUserDataException or InvalidInventoryDataException or InvalidInventoryRequestException or InvalidNotificationDataException => (StatusCodes.Status400BadRequest, "Invalid request", exception.Message),
            EmailAlreadyInUseException => (StatusCodes.Status409Conflict, "Conflict", exception.Message),
            InvalidCredentialsException or UnauthorizedAccessException => (StatusCodes.Status401Unauthorized, "Unauthorized", exception.Message),
            UserNotFoundException or InventoryResourceNotFoundException or NotificationResourceNotFoundException => (StatusCodes.Status404NotFound, "Not found", exception.Message),
            _ => (StatusCodes.Status500InternalServerError, "Server error", "An unexpected error occurred.")
        };

        if (status >= StatusCodes.Status500InternalServerError)
        {
            _logger.LogError(exception, "Unhandled exception while processing {Path}", httpContext.Request.Path);
        }
        else
        {
            _logger.LogInformation("Request to {Path} failed with {Status}: {Detail}", httpContext.Request.Path, status, detail);
        }

        var problem = new ProblemDetails
        {
            Status = status,
            Title = title,
            Detail = detail,
            Instance = httpContext.Request.Path
        };
        problem.Extensions["traceId"] = httpContext.TraceIdentifier;
        if (exception is EmailVerificationException) problem.Extensions["code"] = "email_verification_failed";
        if (exception is SmtpConfigurationException or SmtpDeliveryException) problem.Extensions["code"] = "email_delivery_unavailable";
        if (exception is VapidConfigurationException) problem.Extensions["code"] = "web_push_not_configured";
        if (exception is PushSubscriptionAlreadyClaimedException) problem.Extensions["code"] = "push_subscription_conflict";
        httpContext.Response.StatusCode = status;
        httpContext.Response.ContentType = "application/problem+json";
        await httpContext.Response.WriteAsJsonAsync(problem, cancellationToken);
        return true;
    }
}
