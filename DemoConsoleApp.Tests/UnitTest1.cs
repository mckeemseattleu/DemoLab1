using DemoConsoleApp;
using Xunit;

public class CalculatorTests
{
    [Fact]
    public void Add_ReturnsCorrectValue()
    {
        Assert.Equal(5, Calculator.Add(2, 3));
    }
}

