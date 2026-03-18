

while (true)
{
    List<int> numbers = new List<int>();

    for (int i = 0; i < 100000; i++)
    {
        numbers.Add(i);
    }
    
    Console.Write(numbers);
}