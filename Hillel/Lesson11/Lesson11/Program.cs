Console.WriteLine("Hello, World!");

Car toyota = new Car();

int desiredSpeed = 120;

toyota.Drive(driveMode: "sport", desiredSpeed: desiredSpeed);


decimal number1 = 12;
decimal number2 = 13;

int number3 = 14;
int number4 = 15;

var result = Calculator.Add(number1, number2, 56);
var result2 = Calculator.Add(number3, number4);

List<int> myNumbers = new List<int>();
myNumbers.Add(1);

MyList<int> muNumbers2 = new MyList<int>();
muNumbers2.Add(7);
muNumbers2.Remove(7);

Calculator.CompareTo(number1, number2);
Calculator.CompareTo(number3, number4);


Dictionary<int, string> myDictionary = new Dictionary<int, string>();



List<CommentToTrainModel> comments = new List<CommentToTrainModel>(500_000);


public class Car
{
    public void Drive(int desiredSpeed, string driveMode = "normal")
    {
        desiredSpeed = 500;
        AddGasToEngine();
        Console.WriteLine("Driving");

        LogCurrentData("parameter1", "parameter2", "parameter3");
    }

    public (string Status, int Temperature, int Humidity) GetInformation()
    {
        return ("Success", 200, 200);
    }

    private void AddGasToEngine()
    {
        //Console.WriteLine("Adding gas to engine");
    }

    private void LogCurrentData(params string[] message)
    {
    }
}

public class Parser
{
    public static bool TryParseInt(string input, out int result)
    {
        return int.TryParse(input, out result);
    }
}

public class Calculator
{
    public static int Factorial(int n)
    {
        if (n <= 1)
        {
            return 1;
        }

        return n * Factorial(n - 1);
    }

    public static decimal Add(int a, int b)
    {
        return a + b;
    }

    public static decimal Add(int a, int b, int c)
    {
        return a + b + c;
    }

    public static decimal Add(decimal a, decimal b)
    {
        return a + b;
    }

    public static decimal Add(decimal a, decimal b, decimal c)
    {
        return a + b;
    }

    public static decimal Add(double a, double b)
    {
        return (decimal)(a + b);
    }

    public static decimal Add(byte a, byte b)
    {
        Add(a, b);

        return a + b;
    }

    public static int CompareTo<TCompare>(TCompare parameter1, TCompare parameter2)
    where TCompare : IComparable<TCompare>
    {
        return parameter1.CompareTo(parameter2);
    }
}

public class MyList<T>
where T : IComparable<T>
{
    private T[] _items;

    public void Add(T item)
    {
        _items = _items.Append(item).ToArray();
    }

    public void Remove(T item)
    {
        _items = _items.Where(x => x.CompareTo(item) == 0).ToArray();
    }

    public T this[int index]
    {
        get { return _items[index]; }
    }
}

class CommentToTrainModel
{
    public string Text { get; set; }
    
    public bool GoodComment { get; set; }
}