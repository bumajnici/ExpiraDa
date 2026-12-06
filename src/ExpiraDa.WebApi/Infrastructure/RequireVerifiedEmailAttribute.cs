using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using ExpiraDa.Users.Domain.Users;
using ExpiraDa.Users.Application.Abstractions;
using System.Security.Claims;

namespace ExpiraDa.WebApi.Infrastructure;

/// <summary>Returns a coded 403 ProblemDetails response when the JWT email is unverified.</summary>
[AttributeUsage(AttributeTargets.Method)]
public sealed class RequireVerifiedEmailAttribute() : TypeFilterAttribute(typeof(RequireVerifiedEmailFilter));

/// <summary>Checks the current persisted user verification state before a protected action.</summary>
public sealed class RequireVerifiedEmailFilter(IUserRepository users, IEmailVerificationPolicy emailVerificationPolicy) : IAsyncAuthorizationFilter
{
    /// <inheritdoc />
    public async Task OnAuthorizationAsync(AuthorizationFilterContext context)
    {
        if (!emailVerificationPolicy.IsRequired) return;
        var identifier = context.HttpContext.User.FindFirstValue(ClaimTypes.NameIdentifier) ?? context.HttpContext.User.FindFirstValue("sub");
        if (Guid.TryParse(identifier, out var userId))
        {
            var user = await users.GetByIdAsync(userId, context.HttpContext.RequestAborted);
            if (user?.IsEmailVerified == true) return;
        }
        var problem = new ProblemDetails
        {
            Status = StatusCodes.Status403Forbidden,
            Title = "Email verification required",
            Detail = "Verify your email address before changing inventory data."
        };
        problem.Extensions["code"] = "email_not_verified";
        problem.Extensions["reason"] = "email_not_verified";
        context.Result = new ObjectResult(problem) { StatusCode = StatusCodes.Status403Forbidden, ContentTypes = { "application/problem+json" } };
    }
}
