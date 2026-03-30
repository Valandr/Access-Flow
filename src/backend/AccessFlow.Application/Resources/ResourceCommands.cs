using System.ComponentModel.DataAnnotations;

namespace AccessFlow.Application.Resources;

public sealed record CreateResourceCommand(
    [property: Required]
    [property: StringLength(50, MinimumLength = 2)]
    string Code,
    [property: Required]
    [property: StringLength(120, MinimumLength = 3)]
    string Name,
    [property: Required]
    [property: StringLength(400, MinimumLength = 10)]
    string Description);

public sealed record UpdateResourceCommand(
    [property: Required]
    [property: StringLength(50, MinimumLength = 2)]
    string Code,
    [property: Required]
    [property: StringLength(120, MinimumLength = 3)]
    string Name,
    [property: Required]
    [property: StringLength(400, MinimumLength = 10)]
    string Description,
    bool IsActive);
