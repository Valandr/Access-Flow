namespace AccessFlow.API.Controllers;

public sealed class AccessRequestListQueryParameters : PagedQueryParameters
{
    public string? Status { get; init; }
}
