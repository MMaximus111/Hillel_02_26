Viking viking = new Viking { Name = "Ragnar", Age = 30 };

Console.WriteLine(viking.Name);

Viking vikingCopy = new Viking()
{
    Name = viking.Name,
    Age = viking.Age
};

Console.WriteLine(vikingCopy.Name);


// 



class Viking
{
    public string Name { get; set; }
    public int Age { get; set; }
}