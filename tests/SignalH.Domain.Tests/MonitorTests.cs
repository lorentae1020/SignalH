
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

    [Fact]
    public void Create_WithNullName_ThrowsArgumentNullException()
    {
        Assert.Throws<ArgumentNullException>(() => Monitor.Create(null!));
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void Create_WithEmptyOrWhitespaceName_ThrowsArgumentException(string name)
    {
        Assert.Throws<ArgumentException>(() => Monitor.Create(name));
    }
}
