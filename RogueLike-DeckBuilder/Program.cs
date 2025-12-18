class Entities
{
    public string name;
    public string caracterClass;
    public int level;
}

class Program
{
    static void Main(string[] args)
    {
        Entities hero = new Entities();
        hero.name = "Barbarov";
        hero.caracterClass = "Warrior";
        hero.level = 1;

        Console.WriteLine("Hero Created:");
        Console.WriteLine($"Name: {hero.name}");
        Console.WriteLine($"Class: {hero.caracterClass}");
        Console.WriteLine($"Level: {hero.level}");
    }
}