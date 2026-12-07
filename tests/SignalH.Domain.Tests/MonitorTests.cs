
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

    [Fact]
    public void Create_WithNameExceedingMaxLength_ThrowsArgumentOutOfRangeException()
    {
        // Arrange
        var name = new string('A', 101);

        // Act & Assert
        Assert.Throws<ArgumentOutOfRangeException>(() => Monitor.Create(name));
    }

    [Fact]
    public void Create_WithMaxLengthNameAndSurroundingWhiteSpace_SetsTrimmedName()
    {
        // Arrange: 100 A's plus 2 spaces on each side (104 characters in total)
        var name = "  " + new string('A', 100) + "  ";

        // Act
        var monitor = Monitor.Create(name);

        // Assert
        Assert.Equal(new string('A', 100), monitor.Name);
    }

    [Fact]
    public void Create_WithNameAtMaxLength_SetsName()
    {
        // Arrange
        var name = new string('A', 100);

        // Act
        var monitor = Monitor.Create(name);

        // Assert
        Assert.Equal(100, monitor.Name.Length);
    }

    [Theory]
    [InlineData("Auckland\nWeather")]
    [InlineData("Auckland\tWeather")]
    [InlineData("Auckland\u0007Weather")]
    public void Create_WithControlCharacterInName_ThrowsArgumentException(string name)
    {
        Assert.Throws<ArgumentException>(() => Monitor.Create(name));
    }
}
