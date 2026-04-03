using Lesson9;
using Lesson9.Infrastructure.Database;

// ICar car1 = new Lexus(new DynamoDbConnector());
// ICar car2 = new Ferrari(new MySqlDbConnector());
//
// car1.Accelerate();
// car1.TurnOnMusic();
// car1.Brake();
//
//
// car2.Accelerate();
// car2.TurnOnMusic();
// car2.Brake();


// string[] names = ["Maxim", "John", "Danil", "Peter"];

// string[] sortedNames = names.Where(x => x.Contains('M')).ToArray();
//
// foreach (string sortedName in sortedNames)
// {
//     Console.WriteLine(sortedName);
// }

// string[] uppercaseNames = names.Select(x => x.ToLower()).ToArray();
//
// foreach (string uppercaseName in uppercaseNames)
// {
//     Console.WriteLine(uppercaseName);
// }

// Lexus[] lexus = new Lexus[]
// {
//     new Lexus(new DynamoDbConnector())
//     {
//         Name = "RX 350",
//         Kilometers = 10000
//     },
//     new Lexus(new DynamoDbConnector())
//     {
//         Name = "RX 450",
//         Kilometers = 55000
//     },
//     new Lexus(new DynamoDbConnector())
//     {
//         Name = "RX 500",
//         Kilometers = 20000
//     },
// };
//
// Lexus[] OldestLexuses = lexus.Where(x => x.Kilometers > 30000).ToArray();
//
// foreach (var oldestLexus in OldestLexuses)
// {
//     Console.WriteLine($"Name: {oldestLexus.Name}, Kilometers: {oldestLexus.Kilometers}");
// }

//LINQ language integrated queries

string text = "Hello, world, goodbye";



string result = text.Replace(" ", string.Empty);