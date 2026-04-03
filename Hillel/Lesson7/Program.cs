// List<string> userNames = new List<String>();
//
// while (true)
// {
//     Console.Write("Command (add/show/remove): ");
//
//     string? input = Console.ReadLine();
//
//     if (input == "add")
//     {
//        Console.Write("User name: ");
//        string? userName = Console.ReadLine();
//        
//        userNames.Add(userName!);
//     } 
//     else if (input == "show")
//     {
//         foreach (String userName in userNames)
//         {
//             Console.WriteLine(userName);
//         }
//     }
//     else if (input == "remove")
//     {
//         Console.Write("Enter user name to remove: ");
//         string? userName = Console.ReadLine();
//
//         int currentCount = userNames.Count;
//         
//         userNames.Remove(userName!);
//
//         if (currentCount == userNames.Count)
//         {
//             Console.WriteLine("User name not found");
//         }
//         else
//         {
//             Console.WriteLine("User name was removed successfully");
//         }
//     }
//     else
//     {
//         Console.WriteLine("Error");
//     }
//     
//     Console.WriteLine();
// }

// Dictionary<int, Product> productsByIds = new Dictionary<int, Product>();
//
//
// productsByIds[1] = new Product()
// {
//     Id = 1,
//     Name = "Iphone",
//     Price = 100m
// };
//
// productsByIds[2] = new Product()
// {
//     Id = 2,
//     Name = "Ipad",
//     Price = 100m
// };
//
// productsByIds[3] = new Product()
// {
//     Id = 3,
//     Name = "Air pods",
//     Price = 100m
// };
//
// productsByIds[4] = new Product()
// {
//     Id = 4,
//     Name = "Macbook",
//     Price = 100m
// };
//
// foreach (var product in productsByIds)
// {
//     Console.WriteLine(product.Key);
//     Console.WriteLine(product.Value.Name);
//     Console.WriteLine(product.Value.Price);
//     Console.WriteLine();
// }
//
// Console.Write("Please enter product id: ");
// string? productIdInput = Console.ReadLine();
//
// if (!int.TryParse(productIdInput, out int productId))
// {
//     Console.WriteLine("Incorrent product id");
//     return;
// }
//
// if (!productsByIds.TryGetValue(productId, out Product? resultProduct))
// {
//     Console.WriteLine("Product not found");
//     return;
// }
//
// Console.WriteLine();
// Console.WriteLine(resultProduct);
//
//
// record Product
// {
//     public int Id { get; set; }
//
//     public string Name { get; set; }
//
//     public decimal Price { get; set; }
// }