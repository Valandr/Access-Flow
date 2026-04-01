using System.ComponentModel.DataAnnotations;
using AccessFlow.Application.Contracts;

namespace AccessFlow.Application.Auth;

public sealed record LoginCommand(
    [param: Required]
    [param: EmailAddress]
    [param: StringLength(200)]
    string Email,
    [param: Required]
    [param: StringLength(200, MinimumLength = 8)]
    string Password);

public sealed record LoginResult(UserSummary User);
