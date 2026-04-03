namespace Lesson10;

public class Calculator
{
    public int Add(int a, int b)
    {
        return a + b;
    }

    public int Divide(int a, int b)
    {
        if (b == 0)
        {
            throw new MyOwnDivideByZeroException();
        }
        
        return a / b;
    }
}

public class MyOwnDivideByZeroException : Exception
{
    
}