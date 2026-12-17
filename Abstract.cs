using System;

abstract class GameCharacter
{
    public string name;

    public abstract void UseAbility();

    public void Display()
    {
        Console.WriteLine("\nCharacter: " + name);
    }
}

class Warrior : GameCharacter
{
    public override void UseAbility()
    {
        Console.WriteLine("Uses Powerful Sword Strike!");
    }
}

class Mage : GameCharacter
{
    public override void UseAbility()
    {
        Console.WriteLine("Uses Fireball Magic!");
    }
}

class Archer : GameCharacter
{
    public override void UseAbility()
    {
        Console.WriteLine("Uses Precision Arrow!");
    }
}

class Program
{
    static void Main()
    {
        bool running = true;

        while (running)
        {
            Console.WriteLine("\n===== CHARACTER ABILITIES =====");
            Console.WriteLine("1. Warrior");
            Console.WriteLine("2. Mage");
            Console.WriteLine("3. Archer");
            Console.WriteLine("4. Exit");

            Console.Write("Choose character: ");
            int choice = Convert.ToInt32(Console.ReadLine());

            GameCharacter character = null;

            switch (choice)
            {
                case 1:
                    character = new Warrior();
                    break;

                case 2:
                    character = new Mage();
                    break;

                case 3:
                    character = new Archer();
                    break;

                case 4:
                    running = false;
                    continue;

                default:
                    Console.WriteLine("Invalid choice!");
                    continue;
            }

            Console.Write("Enter character name: ");
            character.name = Console.ReadLine();

            character.Display();
            character.UseAbility();
        }
    }
}