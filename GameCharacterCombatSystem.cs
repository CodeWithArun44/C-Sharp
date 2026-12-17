using System;

abstract class Character
{
    public string name;
    public int health;

    public Character(string n, int h)
    {
        name = n;
        health = h;
    }

    public abstract void Attack();

    public void Display()
    {
        Console.WriteLine("Name: " + name);
        Console.WriteLine("Health: " + health);
    }
}

class Warrior : Character
{
    public Warrior(string n, int h) : base(n, h)
    {
    }

    public override void Attack()
    {
        Console.WriteLine(name + " performs a sword attack!");
    }
}

class Mage : Character
{
    public Mage(string n, int h) : base(n, h)
    {
    }

    public override void Attack()
    {
        Console.WriteLine(name + " casts a magic spell!");
    }
}

class Archer : Character
{
    public Archer(string n, int h) : base(n, h)
    {
    }

    public override void Attack()
    {
        Console.WriteLine(name + " shoots an arrow!");
    }
}

class Program
{
    static void Main()
    {
        Character[] characters =
        {
            new Warrior("Thor", 150),
            new Mage("Merlin", 100),
            new Archer("Legolas", 120)
        };

        foreach (Character character in characters)
        {
            Console.WriteLine("\n--- Character Details ---");

            character.Display();

            character.Attack();
        }
    }
}