using Lesson9.Infrastructure.Database;

namespace Lesson9;

public class Lexus : ICar
{
    private readonly IDbConnector _connector;

    public Lexus(IDbConnector connector)
    {
        _connector = connector;
        Name = "Lexus";
    }
    
    public int Kilometers { get; set; }
    
    public string Name { get; set; }
    
    public void Accelerate()
    {
        _connector.Connect();
        _connector.Insert("Accelerate");

        Kilometers += 10;

        if (Kilometers > 10000)
        {
            ChangeOil();
        }
    }

    public void Brake()
    {
        _connector.Connect();
        _connector.Insert("Brake");
    }

    public void TurnOnMusic()
    {
        _connector.Connect();
        _connector.Insert("Music");
    }
    
    private void ChangeOil()
    {
        _connector.Connect();
        _connector.Insert("Change oil");
    }
}