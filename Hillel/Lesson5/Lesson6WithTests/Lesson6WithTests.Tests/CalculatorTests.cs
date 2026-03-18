namespace Lesson6WithTests.Tests;

public class CalculatorTests
{
    [Fact]
    public void Calculator_Add_Should_AddNumbers_Correctly()
    {
        // Arrange
        Calculator calculator = new Calculator();
        int a = 5;
        int b = 3;
        int expected = 8;

        // Act
        int result = calculator.Add(a, b);

        // Assert
        Assert.Equal(expected, result);
    }

    [Fact]
    public void Calculator_Subtract_Should_SubtractNumbers_Correctly()
    {
        // Arrange
        Calculator calculator = new Calculator();
        int a = 5;
        int b = 3;
        int expected = 2;

        // Act
        int result = calculator.Subtract(a, b);

        // Assert
        Assert.Equal(expected, result);
    }

    [Fact]
    public void Calculator_Multiply_Should_MultiplyNumbers_Correctly()
    {
        // Arrange
        Calculator calculator = new Calculator();
        int a = 5;
        int b = 3;
        int expected = 15;

        // Act
        int result = calculator.Multiply(a, b);

        // Assert

        Assert.Equal(expected, result);
    }

    [Fact]
    public void Calculator_Divide_Should_DivideNumbers_Correctly()
    {
        // Arrange
        Calculator calculator = new Calculator();

        int a = 10;
        int b = 2;
        int expected = 5;

        // Act
        int result = calculator.Divide(a, b);

        // Assert

        Assert.Equal(expected, result);
    }

    [Fact]
    public void Calculator_Divide_Should_ThrowException_When_DividingByZero()
    {
        // Arrange
        Calculator calculator = new Calculator();
        int a = 10;
        int b = 0;

        // Act & Assert
        Assert.Throws<DivideByZeroException>(() => calculator.Divide(a, b));
    }
}