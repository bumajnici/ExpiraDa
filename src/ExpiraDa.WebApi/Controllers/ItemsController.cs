using System.Security.Claims;
using ExpiraDa.Inventory.Application.Contracts;
using ExpiraDa.Inventory.Application.Items;
using ExpiraDa.WebApi.Contracts;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ExpiraDa.WebApi.Infrastructure;

namespace ExpiraDa.WebApi.Controllers;

/// <summary>Provides authenticated inventory item endpoints.</summary>
[ApiController]
[Authorize]
[Route("api")]
public sealed class ItemsController : ControllerBase
{
    private readonly ISender _sender;
    /// <summary>Initializes the controller.</summary>
    /// <param name="sender">The MediatR request dispatcher.</param>
    public ItemsController(ISender sender) => _sender = sender;

    /// <summary>Adds an item to a container owned by the current user.</summary>
    /// <param name="containerId">The destination container identifier.</param>
    /// <param name="request">The new item's details.</param>
    /// <param name="cancellationToken">A token that cancels the request.</param>
    [HttpPost("containers/{containerId:guid}/items")]
    [RequireVerifiedEmail]
    [ProducesResponseType(typeof(ItemDto), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ItemDto>> AddItem(Guid containerId, CreateItemRequest request, CancellationToken cancellationToken)
    {
        var result = await _sender.Send(new AddItemToContainerCommand(GetUserId(), containerId, request.Name,
            request.Category, request.ExpirationDate, request.OpenedAt, request.PeriodAfterOpeningDays), cancellationToken);
        return Created($"/api/items/{result.Id}", result);
    }

    /// <summary>Replaces an item’s editable details for the current user.</summary>
    /// <param name="id">The item identifier.</param>
    /// <param name="request">The replacement item details.</param>
    /// <param name="cancellationToken">A token that cancels the request.</param>
    [HttpPut("items/{id:guid}")]
    [RequireVerifiedEmail]
    [ProducesResponseType(typeof(ItemDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ItemDto>> UpdateItem(Guid id, UpdateItemRequest request, CancellationToken cancellationToken) =>
        Ok(await _sender.Send(new UpdateItemCommand(GetUserId(), id, request.Name, request.Category, request.ExpirationDate,
            request.OpenedAt, request.PeriodAfterOpeningDays), cancellationToken));

    /// <summary>Deletes an item owned by the current user.</summary>
    /// <param name="id">The item identifier.</param>
    /// <param name="cancellationToken">A token that cancels the request.</param>
    [HttpDelete("items/{id:guid}")]
    [RequireVerifiedEmail]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> DeleteItem(Guid id, CancellationToken cancellationToken)
    {
        await _sender.Send(new DeleteItemCommand(GetUserId(), id), cancellationToken);
        return NoContent();
    }

    private Guid GetUserId()
    {
        var value = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? User.FindFirstValue("sub");
        return Guid.TryParse(value, out var userId) ? userId : throw new UnauthorizedAccessException("The access token does not contain a valid user identifier.");
    }
}
