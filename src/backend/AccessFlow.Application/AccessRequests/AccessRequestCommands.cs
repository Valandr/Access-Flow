using System.ComponentModel.DataAnnotations;
using AccessFlow.Application.Common;

namespace AccessFlow.Application.AccessRequests;

public sealed record CreateAccessRequestCommand(
    Guid ResourceId,
    [property: Required]
    [property: StringLength(500, MinimumLength = 10)]
    string BusinessJustification);

public sealed record UpdateAccessRequestDraftCommand(
    [property: Required]
    [property: StringLength(500, MinimumLength = 10)]
    string BusinessJustification);

public sealed record ApproveAccessRequestCommand(
    [property: StringLength(500)]
    string? Comment);

public sealed record RejectAccessRequestCommand(
    [property: Required]
    [property: StringLength(500, MinimumLength = 3)]
    string Comment);

public sealed record CancelAccessRequestCommand(
    [property: StringLength(500)]
    string? Comment);

public sealed record ListAccessRequestsQuery(PageQuery PageQuery, string? Status);
