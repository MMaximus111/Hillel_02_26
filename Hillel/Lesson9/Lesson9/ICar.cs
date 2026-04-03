namespace Lesson9;

public interface ICar
{
    public int Kilometers { get; set; }
    
    public string Name { get; set; }

    public void Accelerate();

    public void Brake();

    public void TurnOnMusic();
}