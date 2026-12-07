namespace SignalH.Domain.Monitors;

public sealed class Monitor
{
    private const int MaximumNameLength = 100;

    public Guid Id { get; }
    public string Name { get; }

    private Monitor(Guid id, string name)
    {
        Id = id;
        Name = name;
    }

    /// Factory method to create a new Monitor instance
    public static Monitor Create(string name)
    {
        string normalizedName = NormalizeName(name);
        Guid id = Guid.NewGuid();
        return new Monitor(id, normalizedName);
    }

    private static string NormalizeName(string name)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        string trimmed = name.Trim();
        ArgumentOutOfRangeException.ThrowIfGreaterThan(trimmed.Length, MaximumNameLength, nameof(name));

        if (trimmed.Any(char.IsControl))
        {
            throw new ArgumentException("Name cannot contain control characters.", nameof(name));
        }
        return trimmed;
    }
}
