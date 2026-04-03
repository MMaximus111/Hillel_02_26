// Console.Write("Enter string to calculate words count: ");
//
// string? input = Console.ReadLine();
//
// string[] wordsArray = input
//     .Split(' ')
//     .Select(x => x.Trim())
//     .Where(x => !string.IsNullOrEmpty(x) && x.Any(char.IsLetter))
//     .ToArray();
//
// Console.WriteLine($"Words count: {wordsArray.Length}");

// Console.Write("Please enter text: ");
// string text = Console.ReadLine()!;
//
// Console.WriteLine();
// Console.Write("Please enter index to start: ");
//
// int index = int.Parse(Console.ReadLine()!);
//
// Console.WriteLine();
//
// Console.Write("Please enter fragment lenght: ");
//
// int length = int.Parse(Console.ReadLine()!);
//
// string fragment = string.Empty;
//
// for (int i = index; i < index + length; i++)
// {
//     fragment += text[i];
// }
//
// Console.WriteLine($"Fragment: {fragment}");

// Console.Write("Please enter text: ");
// string text = Console.ReadLine()!;
//
// text = text.Replace(" ", string.Empty);
//
// int lettersCount = 0;
// int digitsCount = 0;
// int othersCount = 0;
//
// foreach (char c in text)
// {
//     if (char.IsLetter(c))
//     {
//         lettersCount++;
//     }
//     else if (char.IsDigit(c))
//     {
//         digitsCount++;
//     }
//     else
//     {
//         othersCount++;
//     }
// }
//
// Console.WriteLine($"Letters count: {lettersCount}");
// Console.WriteLine($"Digits count: {digitsCount}");
// Console.WriteLine($"Others count: {othersCount}");

// Console.Write("Please enter text: ");
// string text = Console.ReadLine()!;
//
// int theMostPopularCharEntriesCount = 0;
// char theMostPopularChar = char.MinValue;
//
// foreach (char charToCompare in text)
// {
//     if (charToCompare == ' ')
//     {
//         continue;
//     }
//     
//     int currentCharEntries = 0;
//     
//     foreach (char otherChar in text)
//     {
//         if (charToCompare == otherChar)
//         {
//             currentCharEntries++;
//         }
//     }
//
//     if (currentCharEntries >= theMostPopularCharEntriesCount)
//     {
//         theMostPopularCharEntriesCount = currentCharEntries;
//         theMostPopularChar = charToCompare;
//     }
// }
//
// Console.WriteLine($"The most popular char is '{theMostPopularChar}' with {theMostPopularCharEntriesCount} entries");

// Console.Write("Enter the input string: ");
// string input = Console.ReadLine() ?? string.Empty;
//
// Console.Write("Enter text to find: ");
// string toFind = Console.ReadLine() ?? string.Empty;
//
// if (toFind.Length == 0)
// {
//     Console.WriteLine("Search text is empty; cannot count occurrences.");
// }
// else
// {
//     int entriesCount = 0;
//     int searchFrom = 0;
//
//     while (true)
//     {
//         int foundAt = input.IndexOf(toFind, searchFrom, StringComparison.Ordinal);
//         if (foundAt < 0)
//         {
//             break;
//         }
//
//         entriesCount++;
//         searchFrom = foundAt + toFind.Length;
//     }
//
//     Console.WriteLine($"'{toFind}' occurs {entriesCount} times in the input string.");
// }

using Lesson10;

User? maxim = null;

try
{
   Console.WriteLine(maxim.Name);
}
catch (IndexOutOfRangeException exception)
{
    Console.WriteLine(exception.Message);
    Console.WriteLine(exception.StackTrace);
    Console.WriteLine("Successfull catch");
}
catch (NullReferenceException exception)
{
    Console.WriteLine(exception.Message);
    Console.WriteLine(exception.StackTrace);
    Console.WriteLine("Successfull catch");
}
catch (Exception exception)
{
    Console.WriteLine("Basic catch");
}


Calculator calculator = new Calculator();

try
{
    calculator.Divide(10, 0);
}
catch (MyOwnDivideByZeroException e)
{
    Console.WriteLine(e);
}
finally
{
    
}




class User
{
    public string? Name { get; set; }
}