using AccessFlow.Domain.Enums;

namespace AccessFlow.Application.Abstractions;

public interface ICurrentUser
{
    bool IsAuthenticated { get; }

    string? UserId { get; }

    string? Email { get; }

    string? FullName { get; }

    UserRole? Role { get; }
}
