using MyApp;
using Xunit;

namespace MyApp.Tests;

public class CalculatorTests
{
    [Fact]
    public void Add_PositiveNumbers_ReturnsSum()
    {
        var result = Calculator.Add(2, 3);
        Assert.Equal(5, result);
    }

    [Fact]
    public void Add_WithZero_ReturnsOtherNumber()
    {
        var result = Calculator.Add(0, 7);
        Assert.Equal(7, result);
    }

    [Fact]
    public void Add_NegativeNumbers_ReturnsSum()
    {
        var result = Calculator.Add(-4, -6);
        Assert.Equal(-10, result);
    }
}