using System;

class Character
{
    public string name;
    public int health;

    public void Display()
    {
        Console.WriteLine("\nCharacter Name: " + name);
        Console.WriteLine("Health: " + health);
    }
}

class Warrior : Character
{
    public void SpecialAbility()
    {
        Console.WriteLine(name + " uses Sword Attack!");
    }
}

class Mage : Character
{
    public void SpecialAbility()
    {
        Console.WriteLine(name + " uses Fire Magic!");
    }
}

class Archer : Character
{
    public void SpecialAbility()
    {
        Console.WriteLine(name + " uses Arrow Shot!");
    }
}

class Program
{
    static void Main()
    {
        bool running = true;

        while (running)
        {
            Console.WriteLine("\n===== CHARACTER SELECTION =====");
            Console.WriteLine("1. Warrior");
            Console.WriteLine("2. Mage");
            Console.WriteLine("3. Archer");
            Console.WriteLine("4. Exit");

            Console.Write("Choose character: ");
            int choice = Convert.ToInt32(Console.ReadLine());

            if (choice == 4)
            {
                running = false;
                continue;
            }

            if (choice < 1 || choice > 3)
            {
                Console.WriteLine("Invalid choice!");
                continue;
            }

            Console.Write("Enter character name: ");
            string name = Console.ReadLine();

            Console.Write("Enter health: ");
            int health = Convert.ToInt32(Console.ReadLine());

            if (choice == 1)
            {
                Warrior warrior = new Warrior();
                warrior.name = name;
                warrior.health = health;

                warrior.Display();
                warrior.SpecialAbility();
            }
            else if (choice == 2)
            {
                Mage mage = new Mage();
                mage.name = name;
                mage.health = health;

                mage.Display();
                mage.SpecialAbility();
            }
            else
            {
                Archer archer = new Archer();
                archer.name = name;
                archer.health = health;

                archer.Display();
                archer.SpecialAbility();
            }
        }
    }
}