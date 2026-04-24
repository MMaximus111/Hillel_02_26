//
// Boeing boeing = new Boeing();
// AirBus airBus = new AirBus();
// Car car = new Car();
// IVehicle vehicle = new Rocket(string.Empty);
//
// vehicle.DisplayVehicleInfo();
//
// // boeing.DisplayVehicleInfo();
// // airBus.DisplayVehicleInfo();
// // car.DisplayVehicleInfo();
//
// TripCalculator tripCalculator = new TripCalculator();
//
// tripCalculator.CalculateTripPricePerPerson(vehicle);
// tripCalculator.CalculateTripPricePerPerson(car);
// tripCalculator.CalculateTripPricePerPerson(airBus);
// tripCalculator.CalculateTripPricePerPerson(boeing);
//
// int.TryParse("123", out int result);
//
//
// public class TripCalculator
// {
//     public decimal CalculateTripPricePerPerson(IVehicle vehicle)
//     {
//         return vehicle.TripPrice / vehicle.Seats;
//     }
// }
//
// sealed class Rocket : Vehicle
// {
//     private string _militaryMissionDescription;
//     
//     public Rocket(string militaryMissionDescription)
//         : base("Rocket")
//     {
//         Weight = 50000;
//
//         _militaryMissionDescription = militaryMissionDescription;
//     }
//
//     public override int Seats { get; init; } = 4;
//     public override int MaxSpeed { get; init; } = 15000;
//     public override decimal TripPrice { get; init; } = 10_000_000;
//
//     public int Weight { get; init; }
//
//     public override void Start()
//     {
//         Console.WriteLine("Rocket is starting...");
//         Console.WriteLine("Liftoff!");
//     }
//
//     public override void Refuel()
//     {
//         throw new NotSupportedException("Rocket refueling is not supported in this simulation.");
//     }
//
//     public override void DisplayVehicleInfo()
//     {
//         base.DisplayVehicleInfo();
//         
//         Console.WriteLine($"Weight: {Weight}");
//     }
// }
//
// class AirBus : Plane
// {
//     public AirBus()
//         : base("AirBus")
//     {
//     }
//
//     public override int Seats { get; init; } = 350;
//     public override int MaxSpeed { get; init; } = 950;
//     public override Decimal TripPrice { get; init; } = 35000;
// }
//
// class Boeing : Plane
// {
//     public Boeing()
//         : base("Boeing")
//     {
//     }
//
//     public override int Seats { get; init; } = 500;
//     public override int MaxSpeed { get; init; } = 1000;
//     public override decimal TripPrice { get; init; } = 30000;
// }
//
// abstract class Plane : Vehicle
// {
//     public Plane(string planeName)
//         : base(planeName)
//     {
//     }
//
//     public override void Start()
//     {
//         Console.WriteLine("Plane is starting...");
//         Console.WriteLine("Taking off the land!");
//     }
//
//     public override void Refuel()
//     {
//         Console.WriteLine("Jet fuel is refueling...");
//     }
// }
//
// class Car : Vehicle
// {
//     public Car()
//         : base("Car")
//     {
//     }
//
//     public override int Seats { get; init; } = 5;
//
//     public override int MaxSpeed { get; init; } = 180;
//     public override decimal TripPrice { get; init; } = 200;
//
//     public override void Start()
//     {
//         Console.WriteLine("Car is starting...");
//         Console.WriteLine("Vroom vroom!");
//     }
//
//     public override void Refuel()
//     {
//         Console.WriteLine("Gas is refueling...");
//     }
// }
//
// abstract class Vehicle : IVehicle
// {
//     protected Vehicle(string vehicleName)
//     {
//         VehicleName = vehicleName;
//     }
//
//     public string VehicleName { get; init; }
//     
//     public abstract int Seats { get; init; }
//     
//     public abstract int MaxSpeed { get; init; }
//     
//     public abstract decimal TripPrice { get; init; }
//     
//     public abstract void Start();
//
//     public abstract void Refuel();
//
//     public virtual void DisplayVehicleInfo()
//     {
//         Console.WriteLine($"Vehicle Name: {VehicleName}");
//         Console.WriteLine($"Seats: {Seats}");
//         Console.WriteLine($"Max Speed: {MaxSpeed}");
//     }
// }
//
// public interface IVehicle
// {
//     string VehicleName { get; }
//     int Seats { get; init; }
//     int MaxSpeed { get; init; }
//     decimal TripPrice { get; init; }
//     void Start();
//     void Refuel();
//     void DisplayVehicleInfo();
// }


Order maximOrder = new Order()
{
    Id = 1,
    FirstName = "Maxim",
    LastName = "Koval",
    AcquiringProvider = AcquiringProvider.Monobank,
    Products = new List<OrderProduct>()
    {
        new OrderProduct()
        {
            Id = 1,
            ProductId = 1,
            Quantity = 2,
            Price = 100
        },
        new OrderProduct()
        {
            Id = 2,
            ProductId = 2,
            Quantity = 1,
            Price = 200
        }
    }
};

IAcquiringProvider acquiringProvider = maximOrder.AcquiringProvider switch
{
    AcquiringProvider.Monobank => new MonobankAcquiring(),
    AcquiringProvider.PrivatBank => new PrivatBankAcquiring(),
    AcquiringProvider.Oschadbank => new OschadbankAcquiring(),
    _ => throw new ArgumentOutOfRangeException()
};

acquiringProvider.CreatePaymentLink(maximOrder);

public class Order
{
    public int Id { get; set; }
    public AcquiringProvider AcquiringProvider { get; set; }
    public string FirstName { get; set; }
    public string LastName { get; set; }
    public List<OrderProduct> Products { get; set; }
}

public class OrderProduct
{
    public int Id { get; set; }
    
    public int ProductId { get; set; }
    
    public int Quantity { get; set; }
    
    public decimal Price { get; set; }
}

public class Product
{
    public int Id { get; set; }
    
    public string Name { get; set; }
    
    public decimal Price { get; set; }
}


/// <summary>
/// //////////////
/// </summary>

public class Result<T>
where T : class
{
    public T? Data { get; set; }
    
    public string? ErrorMessage { get; set; }
    
    public bool Success => ErrorMessage == null;
}

public class CreatePaymentResponse
{
    public required string PaymentLink { get; init; }
}

public class Payment
{
    public decimal Sum { get; set; }
    
    public PaymentStatus Status { get; set; }
    
    public int OrderId { get; set; }
}

public enum PaymentStatus
{
    Success,
    Failed,
    InProgress
}

public enum AcquiringProvider
{
    Monobank,
    PrivatBank,
    Oschadbank
}

public interface IAcquiringProvider
{
    Result<CreatePaymentResponse> CreatePaymentLink(Order order);
    
    Result<string> CancelPaymentLink(Order order);
    
    Result<List<Payment>> GetPaymentsByOrderId(int orderId);

    Result<List<Payment>> GetPayments();
}

public class OschadbankAcquiring : IAcquiringProvider
{
    public Result<CreatePaymentResponse> CreatePaymentLink(Order order)
    {
        throw new NotImplementedException();
    }

    public Result<String> CancelPaymentLink(Order order)
    {
        throw new NotImplementedException();
    }

    public Result<List<Payment>> GetPaymentsByOrderId(Int32 orderId)
    {
        throw new NotImplementedException();
    }

    public Result<List<Payment>> GetPayments()
    {
        throw new NotImplementedException();
    }
}

public class PrivatBankAcquiring : IAcquiringProvider
{
    public Result<CreatePaymentResponse> CreatePaymentLink(Order order)
    {
        throw new NotImplementedException();
    }

    public Result<String> CancelPaymentLink(Order order)
    {
        throw new NotImplementedException();
    }

    public Result<List<Payment>> GetPaymentsByOrderId(Int32 orderId)
    {
        throw new NotImplementedException();
    }

    public Result<List<Payment>> GetPayments()
    {
        throw new NotImplementedException();
    }
}

public class MonobankAcquiring : IAcquiringProvider
{
    private string _baseUrl;

    public MonobankAcquiring()
    {
        _baseUrl = "https://api-monobank.com/";
    }
    
    public Result<CreatePaymentResponse> CreatePaymentLink(Order order)
    {
        HttpClient client = new HttpClient()
        {
            BaseAddress = new Uri(_baseUrl),
            Timeout = TimeSpan.FromSeconds(30)
        };
        
        HttpResponseMessage responseMessage = client.Send(new HttpRequestMessage(HttpMethod.Post, "createPaymentLink"));
        
        return new Result<CreatePaymentResponse>()
        {
            Data = new CreatePaymentResponse()
            {
                PaymentLink = "https://pay.monobank.ua/1234567890"
            }
        };
    }

    public Result<String> CancelPaymentLink(Order order)
    {
        HttpClient client = new HttpClient()
        {
            BaseAddress = new Uri(_baseUrl),
            Timeout = TimeSpan.FromSeconds(30)
        };
        
        HttpResponseMessage responseMessage = client.Send(new HttpRequestMessage(HttpMethod.Post, "cancelPaymentLink"));
        
        return new Result<string>()
        {
            Data = "Cancelled"
        };
    }

    public Result<List<Payment>> GetPaymentsByOrderId(Int32 orderId)
    {
        HttpClient client = new HttpClient()
        {
            BaseAddress = new Uri(_baseUrl),
            Timeout = TimeSpan.FromSeconds(30)
        };
        
        HttpResponseMessage responseMessage = client.Send(new HttpRequestMessage(HttpMethod.Post, "payments/orderId"));
        
        return new Result<List<Payment>>()
        {
            Data = new List<Payment>()
            {
                new Payment()
                {
                    OrderId = orderId,
                    Status = PaymentStatus.Success,
                    Sum = 100
                },
                new Payment()
                {
                    OrderId = orderId,
                    Status = PaymentStatus.Failed,
                    Sum = 200
                }
            }
        };
    }

    public Result<List<Payment>> GetPayments()
    {
        HttpClient client = new HttpClient()
        {
            BaseAddress = new Uri(_baseUrl),
            Timeout = TimeSpan.FromSeconds(30)
        };
        
        HttpResponseMessage responseMessage = client.Send(new HttpRequestMessage(HttpMethod.Post, "payments"));
        
        return new Result<List<Payment>>()
        {
            Data = new List<Payment>()
            {
                new Payment()
                {
                    OrderId = 121212,
                    Status = PaymentStatus.Success,
                    Sum = 100
                },
                new Payment()
                {
                    OrderId = 2323,
                    Status = PaymentStatus.Failed,
                    Sum = 200
                }
            }
        };
    }
}




class Account
{
    public List<Transaction> Transactions { get; set; } = new List<Transaction>();

    public decimal GetBalance()
    {
        decimal balance = 0;

        foreach (var transaction in Transactions)
        {
            if (transaction.Type == TransactionType.Deposit)
            {
                balance += transaction.Amount;
            }
            else if (transaction.Type == TransactionType.Withdrawal)
            {
                balance -= transaction.Amount;
            }
        }

        return balance;
    }
}

class Transaction
{
    public decimal Amount { get; set; }
    
    public TransactionType Type { get; set; }
}

enum TransactionType
{
    Deposit,
    Withdrawal
}
