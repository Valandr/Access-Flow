using System.ComponentModel.DataAnnotations;
using AccessFlow.Application.Common;

namespace AccessFlow.Application.AccessRequests;

public sealed record CreateAccessRequestCommand(
    Guid ResourceId,
    [param: Required]
    [param: StringLength(500, MinimumLength = 10)]
    string BusinessJustification);

public sealed record UpdateAccessRequestDraftCommand(
    [param: Required]
    [param: StringLength(500, MinimumLength = 10)]
    string BusinessJustification);

public sealed record ApproveAccessRequestCommand(
    [param: StringLength(500)]
    string? Comment);

public sealed record RejectAccessRequestCommand(
    [param: Required]
    [param: StringLength(500, MinimumLength = 3)]
    string Comment);

public sealed record CancelAccessRequestCommand(
    [param: StringLength(500)]
    string? Comment);

public sealed record ListAccessRequestsQuery(PageQuery PageQuery, string? Status);
