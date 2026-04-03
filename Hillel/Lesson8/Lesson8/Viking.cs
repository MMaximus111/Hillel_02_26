namespace Lesson8;



public class Viking
{
    public Viking(string name, int age)
    {
        Name = name;
        Age = age;
        Weapons = new List<String>();
    }
    
    public string Name { get; init; }
    
    public int Age { get; init; }
    
    public List<string> Weapons { get; init; }

    public void AddWeapon(string weaponName)
    {
        Weapons.Add(weaponName);

        if (Weapons.Count > 3)
        {
            //KeepAdditionalWeaponInSpecialPlace();
        }
    }

    // returns full information
    public string GetFullInformation()
    {
        return $"Name: {Name}, Age: {Age}, Weapons: {string.Join(", ", Weapons)}";
    }

    public static bool IsGoodViking(int age, params List<string> weapons)
    {
        return age > 18 && age < 40 && weapons.Count > 1;
    }
    
    public static bool IsGoodViking(int age, int weaponsCount)
    {
        return age > 18 && age < 40 && weaponsCount > 1;
    }

    public string GetName()
    {
        if (Age > 18)
        {
            return Name;
        }

        return "-";
    }
}