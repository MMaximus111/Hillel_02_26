// Console.WriteLine("Welcome to the parachute jump simulator!");
// Console.Write("Please enter your name: ");
// string? name = Console.ReadLine();
//
// Console.Write("Enter your age: ");
// string? ageStr = Console.ReadLine();
//
// bool ageParseResult = int.TryParse(ageStr, out int age);
//
// if (ageParseResult)
// {
//     if (age < 18)
//     {
//         Console.WriteLine("Sorry, you must be at least 18 years old to participate.");
//         return;
//     }
//
//     if (age > 60)
//     {
//         Console.WriteLine("Sorry, you must be under 60 years old to participate.");
//         return;
//     }
// }
// else
// {
//     // twenty five
//     string twentyFiveName = "twenty five";
//     string twentyFourName = "twenty four";
//
//     // if (condition1 AND condition2 AND condition3)
//     
//     if (ageStr != null && ageStr.ToLower() == twentyFiveName)
//     {
//         age = 25;
//     }
//     else if (ageStr != null && ageStr.ToLower() == twentyFourName)
//     {
//         age = 24;
//     }
//     else
//     {
//         Console.WriteLine("Sorry, we couldn't understand your age input.");
//         return;
//     }
// }
//
// Console.ForegroundColor = ConsoleColor.DarkMagenta;
// Console.WriteLine($"Great! Welcome, {name} {age}. You are eligible to participate in the parachute jump simulator.");
//
// Console.WriteLine("Let's start the simulation...");
//
// Console.ForegroundColor = ConsoleColor.Blue;
// Console.WriteLine("Judge1, enter your decision: (1 for approve, 0 for reject)");
// string? judge1Input = Console.ReadLine();
//
// Console.WriteLine("Judge2, enter your decision: (1 for approve, 0 for reject)");
// string? judge2Input = Console.ReadLine();
//
// bool judge1ParseResult = int.TryParse(judge1Input, out int judge1Decision);
// bool judge2ParseResult = int.TryParse(judge2Input, out int judge2Decision);
//
// if (judge1ParseResult && judge2ParseResult)
// {
//     Console.ForegroundColor = ConsoleColor.Green;
//     Console.WriteLine("Congratulations, your jump is succesfull!");
// }
// else
// {
//     Console.ForegroundColor = ConsoleColor.DarkRed;
//     Console.WriteLine("Sorry, your jump is rejected by the judges.");
// }
//
// // 1
// // 2 - 10
//

// double number1 = 10;
// double number2 = 7;
// double number3 = 5;
//
// bool result = !(number1 > number2);
//
// Console.WriteLine(result);
//
// Console.WriteLine("Welcome to the best shop!");
//
// Console.Write("Enter product name: ");
// string? productName = Console.ReadLine();
//
// decimal discountPercent = 0;
//
// Console.Write("Enter product price: ");
// string? productPriceStr = Console.ReadLine();
//
//
// switch (productName)
// {
//     case "macbook":
//         discountPercent = 10;
//         break;
//     case "coffee":
//     case "tv":
//     case "computer":
//     case "computersdsd":
//     case "computeasdasdr":
//     case "compusdsdater":
//         discountPercent = 20;
//         break;
//     case "book":
//         discountPercent = 5;
//         break;
//     case "phone":
//         discountPercent = 7;
//         break;
//     case "car":
//         discountPercent = 1;
//         break;
//     case "shirt":
//         discountPercent = 15;
//         break;
//     case "house":
//         discountPercent = 3;
//         break;
//     default:
//         Console.WriteLine("There are no discounts for this product.");
//         return;
// }
//
// if (!decimal.TryParse(productPriceStr, out decimal price))
// {
//     Console.WriteLine("Price must be a decimal number.");
//     return;
// }
//
// decimal total = price - (price / 100 * discountPercent);
//
// Console.WriteLine("Price with discount: " + total);

// switch

// int ageOfPerson1 = 25;
// int ageOfPerson2 = 12;
//
// if (ageOfPerson1 < 18 || ageOfPerson2 < 18)
//     Console.WriteLine("At least one of the persons is under 18 years old.");
//
//
// if (ageOfPerson1 < 18 || ageOfPerson2 < 18)
// {
//     Console.WriteLine("At least one of the persons is under 18 years old.");
// }

class Product
{
    public int Id { get; init; }
    public string Name { get; set; }
    public decimal Price { get; set; }
    public decimal DiscountPercent { get; set; }
}

class UserAccount
{
    public string Name { get; set; }
    public string Email { get; set; }
}

class OrderProduct
{
    public OrderProduct(Int32 productId, Int32 quantity, Int32 orderId, Decimal? price)
    {
        ProductId = productId;
        Quantity = quantity;
        OrderId = orderId;
        if (price == null)
        {
            throw new Exception("Price cannot be null.");
        }
        
        Price = price.Value;
    }

    public int ProductId { get; set; }
    public int Quantity { get; set; }
    public int OrderId { get; set; }
    public decimal Price { get; set; }
}

class Order
{
    public int Id { get; init; }
    public int UserAccountId { get; set; }
    public OrderProduct[] Products { get; set; }
}