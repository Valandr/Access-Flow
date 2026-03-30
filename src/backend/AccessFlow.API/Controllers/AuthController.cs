using AccessFlow.API.Security;
using AccessFlow.Application.Abstractions;
using AccessFlow.Application.Auth;
using AccessFlow.Domain.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace AccessFlow.API.Controllers;

[ApiController]
[Route("api/v1/auth")]
public sealed class AuthController(
    AuthService authService,
    JwtTokenIssuer jwtTokenIssuer,
    ICurrentUser currentUser) : ControllerBase
{
    [AllowAnonymous]
    [EnableRateLimiting("login")]
    [HttpPost("login")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> Login([FromBody] LoginCommand command, CancellationToken cancellationToken)
    {
        var loginResult = await authService.LoginAsync(command, cancellationToken);

        return Ok(new
        {
            accessToken = jwtTokenIssuer.Issue(loginResult.User),
            user = loginResult.User
        });
    }

    [Authorize]
    [HttpGet("me")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public IActionResult Me()
    {
        return Ok(new
        {
            authenticated = currentUser.IsAuthenticated,
            userId = currentUser.UserId,
            email = currentUser.Email,
            fullName = currentUser.FullName,
            role = currentUser.Role ?? UserRole.Employee
        });
    }
}
