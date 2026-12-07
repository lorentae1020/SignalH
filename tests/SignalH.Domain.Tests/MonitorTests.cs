
using Monitor = SignalH.Domain.Monitors.Monitor;

namespace SignalH.Domain.Tests.Monitors;

public class MonitorTests
{
    private const int ValidTimeoutSeconds = 10;

    [Fact]
    public void Create_WithValidName_SetsName()
    {
        // Arrange
        var name = "Auckland Weather";

        // Act
        var monitor = Monitor.Create(name, ValidTimeoutSeconds);

        // Assert
        Assert.Equal("Auckland Weather", monitor.Name);
    }

    [Fact]
    public void Create_WithSurroundingWhiteSpace_TrimsName()
    {
        //Arrange
        var name = "  Auckland Weather  ";

        // Act
        var monitor = Monitor.Create(name, ValidTimeoutSeconds);

        // Assert
        Assert.Equal("Auckland Weather", monitor.Name);
    }

    [Fact]
    public void Create_WithNullName_ThrowsArgumentNullException()
    {
        Assert.Throws<ArgumentNullException>(() => Monitor.Create(null!, ValidTimeoutSeconds));
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void Create_WithEmptyOrWhitespaceName_ThrowsArgumentException(string name)
    {
        Assert.Throws<ArgumentException>(() => Monitor.Create(name, ValidTimeoutSeconds));
    }

    [Fact]
    public void Create_WithNameExceedingMaxLength_ThrowsArgumentOutOfRangeException()
    {
        // Arrange
        var name = new string('A', 101);

        // Act & Assert
        Assert.Throws<ArgumentOutOfRangeException>(() => Monitor.Create(name, ValidTimeoutSeconds));
    }

    [Fact]
    public void Create_WithMaxLengthNameAndSurroundingWhiteSpace_SetsTrimmedName()
    {
        // Arrange: 100 A's plus 2 spaces on each side (104 characters in total)
        var name = "  " + new string('A', 100) + "  ";

        // Act
        var monitor = Monitor.Create(name, ValidTimeoutSeconds);

        // Assert
        Assert.Equal(new string('A', 100), monitor.Name);
    }

    [Fact]
    public void Create_WithNameAtMaxLength_SetsName()
    {
        // Arrange
        var name = new string('A', 100);

        // Act
        var monitor = Monitor.Create(name, ValidTimeoutSeconds);

        // Assert
        Assert.Equal(100, monitor.Name.Length);
    }

    [Theory]
    [InlineData("Auckland\nWeather")]
    [InlineData("Auckland\tWeather")]
    [InlineData("Auckland\u0007Weather")]
    public void Create_WithControlCharacterInName_ThrowsArgumentException(string name)
    {
        Assert.Throws<ArgumentException>(() => Monitor.Create(name, ValidTimeoutSeconds));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    [InlineData(31)]
    public void Create_WithTimeoutOutOfRange_ThrowsArgumentOutOfRangeException(int timeoutSeconds)
    {
        string name = "Auckland";
        Assert.Throws<ArgumentOutOfRangeException>(() => Monitor.Create(name, timeoutSeconds));
    }

    [Theory]
    [InlineData(1)]
    [InlineData(30)]
    public void Create_WithTimeoutAtBoundary_SetsTimeoutSeconds(int timeoutSeconds)
    {
        // Arrange
        string name = "Auckland";

        //Act
        Monitor monitor = Monitor.Create(name, timeoutSeconds);

        //Assert
        Assert.Equal(timeoutSeconds, monitor.TimeoutSeconds);
    }
}
