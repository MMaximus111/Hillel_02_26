using Newtonsoft.Json;

namespace Lesson9.Infrastructure.Database;

public class DynamoDbConnector : IDbConnector
{
    public void Connect()
    {
        // connect to db
    }

    public void Insert(object obj)
    {
        // insert some data
        Console.WriteLine($"DYNAMO_DB {JsonConvert.SerializeObject(obj)}");
    }

    public void Update(object obj)
    {
        // update object
    }

    public void Delete(object obj)
    {
        // delete object
    }
}