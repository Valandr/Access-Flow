using AccessFlow.Application.Abstractions;
using AccessFlow.Application.Contracts;
using System.Security;

namespace AccessFlow.Application.Auth;

public sealed class AuthService(
    IUserRepository userRepository,
    IPasswordHasher passwordHasher)
{
    public async Task<LoginResult> LoginAsync(LoginCommand command, CancellationToken cancellationToken)
    {
        var email = command.Email.Trim().ToLowerInvariant();

        if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(command.Password))
        {
            throw new SecurityException("Email and password are required.");
        }

        var user = await userRepository.FindByEmailAsync(email, cancellationToken);

        if (user is null || !passwordHasher.Verify(command.Password, user.PasswordHash))
        {
            throw new UnauthorizedAccessException("Invalid credentials.");
        }

        return new LoginResult(new UserSummary(user.Id, user.Email, user.FullName, user.Role));
    }
}
