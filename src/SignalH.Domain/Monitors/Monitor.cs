namespace SignalH.Domain.Monitors;

public sealed class Monitor
{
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
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        var id = Guid.NewGuid();
        name = name.Trim();
        return new Monitor(id, name);
    }
}
