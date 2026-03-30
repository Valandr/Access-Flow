using AccessFlow.Application.Abstractions;

namespace AccessFlow.Infrastructure.Services;

public sealed class SystemClock : IClock
{
    public DateTimeOffset UtcNow => DateTimeOffset.UtcNow;
}
