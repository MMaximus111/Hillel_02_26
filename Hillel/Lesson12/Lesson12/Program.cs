
// int factorial = CalculateFactorial(5);
//
// Console.WriteLine(factorial);
//
//
// int CalculateFactorial(int number)
// {
//     int result = 1;
//
//     for (int i = 2; i <= number; i++)
//     {
//         result *= i;
//     }
//     
//     return result;
// }

// Console.WriteLine(ReverseString1("Hello, World!"));
//
// string ReverseString1(string str)
// {
//     return new string(str.Reverse().ToArray());
// }
//
//

// Console.WriteLine(IsPalyndrome("madam"));
//
// bool IsPalyndrome(string text)
// {
//     return text == ReverseString(text);
// }
//
// string ReverseString(string str) => new string(str.Reverse().ToArray());

// int[] array = [1, 2, 3, 4, 5];
//
// Console.WriteLine(CalculateSum(array));
// Console.WriteLine(array.Sum());
//
// Console.WriteLine(array.CustomSum());
// Console.WriteLine(ArrayExtensions.CustomSum(array));
//
// int CalculateSum(params int[] numbers)
// {
//     int sum = 0;
//
//     foreach (int number in numbers)
//     {
//         sum += number;
//     }
//
//     return sum;
// }
//
//
// public static class ArrayExtensions
// {
//     public static int CustomSum(this int[] array)
//     {
//         int sum = 0;
//
//         foreach (int number in array)
//         {
//             sum += number;
//         }
//
//         return sum;
//     }
// }
//

// Console.WriteLine(CalculateVowels("Hello, World!"));
//
// int CalculateVowels(string text)
// {
//     const string vowels = "AEIOUaeiou";
//     
//     return text.Count(c => vowels.Contains(c));
// }

// User maxim = new User("Maxim", "maxim@gmail.com", DateTime.Now, "hashedkldjksddfjdlf", "https://awatar.com/maxim");
// User petro = new User("Petro", "petro@gmail.com", DateTime.Now, "dxzczxcxzc");
//
// UserDto maximDto = new UserDto()
// {
//     Name = "Maxim",
//     Email = maxim.Email,
//     DateOfBirth = maxim.DateOfBirth,
//     PasswordHash = maxim.PasswordHash
// };

// public
// private
// internal
// protected

// public class UserDto
// {
//     public required string Name { get; init; }
//     public required string Email { get; init; }
//     public required DateTime DateOfBirth { get; init; }
//     public required string? PasswordHash { get; init; }
//     public string? AwatarUrl { get; init; }
// }
//
// internal class User
// {
//     private string _email;
//     
//     public User(string name, string email, DateTime dateOfBirth, string passwordHash)
//     {
//         _email = name;
//         Email = email;
//         DateOfBirth = dateOfBirth;
//         PasswordHash = passwordHash;
//     }
//     
//     public User(string name, string email, DateTime dateOfBirth, string passwordHash, string? awatarUrl)
//     {
//         Name = name;
//         _email = email;
//         DateOfBirth = dateOfBirth;
//         PasswordHash = passwordHash;
//         AwatarUrl = awatarUrl;
//     }
//     
//     public string Name { get; }
//     
//     public string Email
//     {
//         get => _email;
//         set
//         {
//             if (value.Length > 100 || !value.Contains("@"))
//             {
//                 throw new ArgumentException("Invalid email address");
//             }
//             
//             _email = value.Trim();
//         }
//     }
//
//     public DateTime DateOfBirth { get; set; }
//     
//     public string PasswordHash { get; private set; }
//     
//     public string? AwatarUrl { get; set; }
//
//     public void ChangePassword(string password)
//     {
//         PasswordHash = HashPassword(password);
//     }
//
//     private string HashPassword(string password)
//     {
//         return password.Reverse().ToString()!;
//     }
// }


Chevrolet chevrolet1 = new Chevrolet("1G1JC1244T7254321", CarColor.CherryRed);
Chevrolet chevrolet2 = new Chevrolet("1G1JC124sdfsdf4T7254322", CarColor.CherryBlue);
Chevrolet chevrolet3 = new Chevrolet("1G1JC1dfdf244T7254322", CarColor.CherryBlue);
Chevrolet chevrolet4 = new Chevrolet("1G1JC12dfsdfsdf44T7254322", CarColor.CherryOrange);

Cadillac cadillac1 = new Cadillac(CarColor.CherryGreen, "1G6KD54Y43U123456");
Cadillac cadillac2 = new Cadillac(CarColor.CherryYellow, "1G6KD54Y43U123457");
Cadillac cadillac3 = new Cadillac(CarColor.CherryRed, "1G6KD54Y43U123458");
Cadillac cadillac4 = new Cadillac(CarColor.CherryBlue, "1G6KD54Y43U123459");

Console.WriteLine($"Chevrolet 1: {chevrolet1.Brand}, {chevrolet1.Segment}, {chevrolet1.Color}, {chevrolet1.HorsePowers} HP, ${chevrolet1.Price}, VIN: {chevrolet1.VinNumber}");

chevrolet1.Drive();
cadillac1.Drive();

public class Chevrolet : GeneralMotorsCar
{
    public Chevrolet(string vinNumber, CarColor color)
    {
        Color = color;
        VinNumber = vinNumber;
    }
    
    public override GeneralMotorsBrandName Brand { get; init; } = GeneralMotorsBrandName.Chevrolet;
    public override CarSegment Segment { get; }  = CarSegment.Basic;
    public override CarColor Color { get; }
    public override int HorsePowers { get; set; } = 200;
    public override decimal Price { get; set; } = 15000m;
    public override string VinNumber { get; }
}

public class Cadillac : GeneralMotorsCar
{
    public Cadillac(CarColor color, String vinNumber)
    {
        Color = color;
        VinNumber = vinNumber;
    }

    public override GeneralMotorsBrandName Brand { get; init; } = GeneralMotorsBrandName.Cadillac;
    public override CarSegment Segment { get; } = CarSegment.Luxury;
    public override CarColor Color { get; }
    public override int HorsePowers { get; set; } = 350;
    public override decimal Price { get; set; } = 25000m;
    public override string VinNumber { get; }
}

public abstract class GeneralMotorsCar
{
    public abstract GeneralMotorsBrandName Brand { get; init; }
    
    public abstract CarSegment Segment { get; }
    
    public abstract CarColor Color { get; }
    
    public abstract int HorsePowers { get; set; }
    
    public abstract decimal Price { get; set; }
    
    public abstract string VinNumber { get; }

    public string Country { get; } = "France";

    public void Drive()
    {
        Console.WriteLine($"{VinNumber} is driving");
    }
}

public enum CarSegment
{
    Luxury = 1,
    Basic = 2
}

public enum GeneralMotorsBrandName
{
    Chevrolet = 1,
    Cadillac = 2,
    Buick = 3
}

public enum CarColor
{
    CherryRed = 1,
    CherryBlue = 2,
    CherryGreen = 3,
    CherryYellow = 4,
    CherryOrange = 5,
}
