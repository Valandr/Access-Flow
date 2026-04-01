using System.ComponentModel.DataAnnotations;

namespace AccessFlow.Application.Resources;

public sealed record CreateResourceCommand(
    [param: Required]
    [param: StringLength(50, MinimumLength = 2)]
    string Code,
    [param: Required]
    [param: StringLength(120, MinimumLength = 3)]
    string Name,
    [param: Required]
    [param: StringLength(400, MinimumLength = 10)]
    string Description);

public sealed record UpdateResourceCommand(
    [param: Required]
    [param: StringLength(50, MinimumLength = 2)]
    string Code,
    [param: Required]
    [param: StringLength(120, MinimumLength = 3)]
    string Name,
    [param: Required]
    [param: StringLength(400, MinimumLength = 10)]
    string Description,
    bool IsActive);
