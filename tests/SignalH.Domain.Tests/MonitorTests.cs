
using Monitor = SignalH.Domain.Monitors.Monitor;

namespace SignalH.Domain.Tests.Monitors;

public class MonitorTests
{
    [Fact]
    public void Create_WithValidName_SetsName()
    {
        // Arrange
        var name = "Auckland Weather";

        // Act
        var monitor = Monitor.Create(name);

        // Assert
        Assert.Equal("Auckland Weather", monitor.Name);
    }

    [Fact]
    public void Create_WithSurroundingWhiteSpace_TrimsName()
    {
        //Arrange
        var name = "  Auckland Weather  ";

        // Act
        var monitor = Monitor.Create(name);

        // Assert
        Assert.Equal("Auckland Weather", monitor.Name);
    }
}
