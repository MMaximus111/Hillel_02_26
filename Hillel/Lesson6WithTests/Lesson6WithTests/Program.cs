
// 1

// const decimal converterToCentimeters = 2.54m;
//
// while (true)
// {
//    Console.Write("Enter a length in inches: ");
//    
//    string? input = Console.ReadLine();
//
//    if (!decimal.TryParse(input, out decimal inchesToConvert))
//    {
//       Console.WriteLine("Invalid input. Please enter a valid number.");
//       continue;
//    }
//    
//    Console.WriteLine($"{inchesToConvert} inches is equal to {inchesToConvert * converterToCentimeters} centimeters.");
// }

// 2

// for (int i = 0; i < 10; i++)
// {
//     decimal randomNumber = (decimal)(Random.Shared.Next(0, 10001));
//     Console.WriteLine(randomNumber / 100);
// }

// 3

// const int numberToCheck = 13;
//
// for (int i = 10; i < 100; i++)
// {
//     // 78 -> "78" -> ['7', '8'] -> [7, 8]
//     
//     int[] numbers = i.ToString().Select(charElement => int.Parse(charElement.ToString())).ToArray();
//
//     int sum = 0;
//     
//     foreach (int number in numbers)
//     {
//         sum += number * number;
//     }
//
//     if (sum % numberToCheck == 0)
//     {
//         Console.WriteLine(i);
//     }
// }

// Console.WriteLine("------------------");
//
// for (int i = 10; i < 100; i++)
// {
//     int[] numbers = i.ToString().Select(charElement => int.Parse(charElement.ToString())).ToArray();
//
//     int sum = 0;
//     
//     foreach (int number in numbers)
//     {
//         sum += number;
//     }
//     
//     int resultSum = sum + sum * sum;
//
//     if (resultSum == i)
//     {
//         Console.WriteLine(i);
//     }
// }
//
//

// const string addToCartCommand = "add";
// const string getBillCommand = "bill";
//
// List<Product> products = new List<Product>();
//
// while (true)
// {
//     Console.Write("Enter a command (add, bill): ");
//     string? command = Console.ReadLine();
//
//     if (command == addToCartCommand)
//     {
//         Console.Write("Enter product name: ");
//         string? productName = Console.ReadLine();
//         
//         Console.Write("Enter product price: ");
//         string? productPriceInput = Console.ReadLine();
//         
//         if (decimal.TryParse(productPriceInput, out decimal productPrice))
//         {
//             products.Add(new Product { Name = productName!, Price = productPrice });
//             Console.WriteLine($"Added {productName} to cart.");
//         }
//         else
//         {
//             Console.WriteLine("Invalid price. Please enter a valid number.");
//         }
//     }
//     else if (command == getBillCommand)
//     {
//         Console.WriteLine();
//         Console.WriteLine("--------------------------");
//
//         decimal total = 0;
//         
//         foreach (Product product in products)
//         {
//             Console.WriteLine($"| {product.Name} {product.Price}$");
//             total += product.Price;
//         }
//         
//         Console.WriteLine("--------------------------");
//         Console.WriteLine($"Total: {total}$");
//     }
// }
//
// class Product
// {
//     public required string Name { get; init; }
//     public required decimal Price { get; init; }
// }
//

// const int depositPercent = 7;
//
// Console.Write("Enter the initial deposit amount: ");
// string? depositInput = Console.ReadLine();
//
// decimal deposit = decimal.Parse(depositInput!);
//
// Console.Write("Enter month count: ");
//
// int monthCount = int.Parse(Console.ReadLine()!);
//
// for (int i = 1; i <= monthCount; i++)
// {
//     deposit += deposit / 100 * depositPercent;
// }
//
// deposit = Math.Round(deposit, 2);
//
// Console.WriteLine($"After {monthCount} months, the deposit will be: {deposit}$");

// while (true)
// {
//     Console.Write("Number1: ");
//     int number1 = int.Parse(Console.ReadLine()!);
//     
//     Console.Write("Number2: ");
//     int number2 = int.Parse(Console.ReadLine()!);
//
//     if (number1 > 10 || number1 < 0 || number2 > 10 || number2 < 0)
//     {
//         Console.WriteLine("Invalid input. Please enter numbers between 0 and 10.");
//         continue;
//     }
//     
//     Console.WriteLine(number1 * number2);
//     break;
// }


using Lesson6WithTests;

Calculator myCalculator = new Calculator();

int result = myCalculator.Add(5, 3);

Console.WriteLine(result);