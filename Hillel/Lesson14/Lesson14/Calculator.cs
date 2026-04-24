namespace Lesson14;

public class Calculator
{
    public int Add(int a, int b)
    {
        if (a >= 2_000_000_000 || b >= 20_000)
        {
            throw new CalculatorOverflowException("Too big numbers");
        }
        
        return a + b;
    }
}

public class CalculatorOverflowException : OverflowException
{
    public CalculatorOverflowException(string message)
        : base(message)
    {
    }
}