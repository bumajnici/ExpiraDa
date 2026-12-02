using System.Security.Claims;
using ExpiraDa.Inventory.Application.Containers;
using ExpiraDa.Inventory.Application.Contracts;
using ExpiraDa.Inventory.Domain.Containers;
using ExpiraDa.Inventory.Domain.Items;
using ExpiraDa.WebApi.Contracts;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ExpiraDa.WebApi.Infrastructure;

namespace ExpiraDa.WebApi.Controllers;

/// <summary>Provides authenticated inventory container endpoints.</summary>
[ApiController]
[Authorize]
[Route("api/containers")]
public sealed class ContainersController : ControllerBase
{
    private readonly ISender _sender;
    /// <summary>Initializes the controller.</summary>
    /// <param name="sender">The MediatR request dispatcher.</param>
    public ContainersController(ISender sender) => _sender = sender;

    /// <summary>Lists the current user's containers and item status counts.</summary>
    /// <param name="sortOrder">Container order: Alphabetical, CriticalFirst, or ExpirationDate.</param>
    /// <param name="cancellationToken">A token that cancels the request.</param>
    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyList<ContainerSummaryDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<IReadOnlyList<ContainerSummaryDto>>> GetContainers([FromQuery] ListSortOrder sortOrder = ListSortOrder.Alphabetical, CancellationToken cancellationToken = default) =>
        Ok(await _sender.Send(new GetUserContainersQuery(GetUserId(), sortOrder), cancellationToken));

    /// <summary>Creates a container for the current user.</summary>
    /// <param name="request">The container name and default item order.</param>
    /// <param name="cancellationToken">A token that cancels the request.</param>
    [HttpPost]
    [RequireVerifiedEmail]
    [ProducesResponseType(typeof(ContainerSummaryDto), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<ContainerSummaryDto>> CreateContainer(CreateContainerRequest request, CancellationToken cancellationToken)
    {
        var result = await _sender.Send(new CreateContainerCommand(GetUserId(), request.Name, request.DefaultSortOrder), cancellationToken);
        return CreatedAtAction(nameof(GetContainer), new { id = result.Id }, result);
    }

    /// <summary>Gets one of the current user's containers with optional item search and order.</summary>
    /// <param name="id">The container identifier.</param>
    /// <param name="search">Optional case-insensitive name or category filter.</param>
    /// <param name="sortBy">Item order: CriticalFirst, ExpirationDate, or Name.</param>
    /// <param name="cancellationToken">A token that cancels the request.</param>
    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(ContainerDetailDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ContainerDetailDto>> GetContainer(Guid id, [FromQuery] string? search,
        [FromQuery] ItemSortOrder sortBy = ItemSortOrder.CriticalFirst, CancellationToken cancellationToken = default) =>
        Ok(await _sender.Send(new GetContainerByIdQuery(GetUserId(), id, search, sortBy), cancellationToken));

    /// <summary>Updates the current user's container name and/or default item order.</summary>
    /// <param name="id">The container identifier.</param>
    /// <param name="request">The fields to update.</param>
    /// <param name="cancellationToken">A token that cancels the request.</param>
    [HttpPut("{id:guid}")]
    [RequireVerifiedEmail]
    [ProducesResponseType(typeof(ContainerSummaryDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ContainerSummaryDto>> UpdateContainer(Guid id, UpdateContainerRequest request, CancellationToken cancellationToken) =>
        Ok(await _sender.Send(new UpdateContainerCommand(GetUserId(), id, request.Name, request.DefaultSortOrder), cancellationToken));

    /// <summary>Deletes the current user's container and its items.</summary>
    /// <param name="id">The container identifier.</param>
    /// <param name="cancellationToken">A token that cancels the request.</param>
    [HttpDelete("{id:guid}")]
    [RequireVerifiedEmail]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> DeleteContainer(Guid id, CancellationToken cancellationToken)
    {
        await _sender.Send(new DeleteContainerCommand(GetUserId(), id), cancellationToken);
        return NoContent();
    }

    private Guid GetUserId()
    {
        var value = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? User.FindFirstValue("sub");
        return Guid.TryParse(value, out var userId) ? userId : throw new UnauthorizedAccessException("The access token does not contain a valid user identifier.");
    }
}
