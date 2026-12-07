namespace SignalH.Domain.Monitors;

public sealed class Monitor
{
    private const int MaximumNameLength = 100;
    private const int MinimumTimeoutSeconds = 1;
    private const int MaximumTimeoutSeconds = 30;

    public Guid Id { get; }
    public string Name { get; }

    public int TimeoutSeconds { get; }

    private Monitor(Guid id, string name, int timeoutSeconds)
    {
        Id = id;
        Name = name;
        TimeoutSeconds = timeoutSeconds;
    }

    /// Factory method to create a new Monitor instance
    public static Monitor Create(string name, int timeoutSeconds)
    {
        string normalizedName = NormalizeName(name);
        ArgumentOutOfRangeException.ThrowIfLessThan(value: timeoutSeconds,
                                                    other: MinimumTimeoutSeconds,
                                                    paramName: nameof(timeoutSeconds));

        ArgumentOutOfRangeException.ThrowIfGreaterThan(value: timeoutSeconds,
                                                       other: MaximumTimeoutSeconds,
                                                       paramName: nameof(timeoutSeconds));
        Guid id = Guid.NewGuid();
        return new Monitor(id, normalizedName, timeoutSeconds);
    }

    private static string NormalizeName(string name)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        string trimmed = name.Trim();
        ArgumentOutOfRangeException.ThrowIfGreaterThan(value: trimmed.Length,
                                                       other: MaximumNameLength,
                                                       paramName: nameof(name));

        if (trimmed.Any(char.IsControl))
        {
            throw new ArgumentException("Name cannot contain control characters.", nameof(name));
        }
        return trimmed;
    }
}
