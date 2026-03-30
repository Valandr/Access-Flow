namespace AccessFlow.Infrastructure.Persistence;

public sealed class RequestNumberSequence
{
    public string Name { get; set; } = string.Empty;

    public int NextValue { get; set; }
}
