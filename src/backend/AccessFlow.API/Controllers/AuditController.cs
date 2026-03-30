using AccessFlow.Application.Audit;
using AccessFlow.Application.Common;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AccessFlow.API.Controllers;

[ApiController]
[Authorize(Roles = "Manager,Admin")]
[Route("api/v1/audit")]
public sealed class AuditController(AuditService auditService) : ControllerBase
{
    [HttpGet]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAll([FromQuery] PagedQueryParameters query, CancellationToken cancellationToken = default)
    {
        return Ok(await auditService.ListAsync(new PageQuery(query.Page, query.PageSize), cancellationToken));
    }

    [HttpGet("dashboard")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> GetDashboard(CancellationToken cancellationToken)
    {
        return Ok(await auditService.GetDashboardAsync(cancellationToken));
    }
}
