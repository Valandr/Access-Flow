using System.ComponentModel.DataAnnotations;
using AccessFlow.Application.Contracts;

namespace AccessFlow.Application.Auth;

public sealed record LoginCommand(
    [property: Required]
    [property: EmailAddress]
    [property: StringLength(200)]
    string Email,
    [property: Required]
    [property: StringLength(200, MinimumLength = 8)]
    string Password);

public sealed record LoginResult(UserSummary User);
