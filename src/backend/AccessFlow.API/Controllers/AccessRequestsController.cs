using AccessFlow.Application.AccessRequests;
using AccessFlow.Application.Common;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AccessFlow.API.Controllers;

[ApiController]
[Authorize]
[Route("api/v1/access-requests")]
public sealed class AccessRequestsController(AccessRequestService accessRequestService) : ControllerBase
{
    [HttpGet]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAll(
        [FromQuery] AccessRequestListQueryParameters query,
        CancellationToken cancellationToken = default)
    {
        return Ok(await accessRequestService.ListAsync(new ListAccessRequestsQuery(new PageQuery(query.Page, query.PageSize), query.Status), cancellationToken));
    }

    [HttpGet("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetById(Guid id, CancellationToken cancellationToken)
    {
        var result = await accessRequestService.GetByIdAsync(id, cancellationToken);
        return result is null ? NotFound() : Ok(result);
    }

    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created)]
    public async Task<IActionResult> Create([FromBody] CreateAccessRequestCommand command, CancellationToken cancellationToken)
    {
        var result = await accessRequestService.CreateAsync(command, cancellationToken);
        return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
    }

    [HttpPut("{id:guid}/draft")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> UpdateDraft(Guid id, [FromBody] UpdateAccessRequestDraftCommand command, CancellationToken cancellationToken)
    {
        return Ok(await accessRequestService.UpdateDraftAsync(id, command, cancellationToken));
    }

    [HttpPost("{id:guid}/submit")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> Submit(Guid id, CancellationToken cancellationToken)
    {
        return Ok(await accessRequestService.SubmitAsync(id, cancellationToken));
    }

    [HttpPost("{id:guid}/approve")]
    [Authorize(Roles = "Manager,Admin")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> Approve(Guid id, [FromBody] ApproveAccessRequestCommand command, CancellationToken cancellationToken)
    {
        return Ok(await accessRequestService.ApproveAsync(id, command, cancellationToken));
    }

    [HttpPost("{id:guid}/reject")]
    [Authorize(Roles = "Manager,Admin")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> Reject(Guid id, [FromBody] RejectAccessRequestCommand command, CancellationToken cancellationToken)
    {
        return Ok(await accessRequestService.RejectAsync(id, command, cancellationToken));
    }

    [HttpPost("{id:guid}/cancel")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> Cancel(Guid id, [FromBody] CancelAccessRequestCommand command, CancellationToken cancellationToken)
    {
        return Ok(await accessRequestService.CancelAsync(id, command, cancellationToken));
    }
}
