using System;

interface IEquipment
{
    void Equip();
    void Use();
}

class Sword : IEquipment
{
    public void Equip()
    {
        Console.WriteLine("Sword equipped!");
    }

    public void Use()
    {
        Console.WriteLine("Attacking enemy with sword!");
    }
}

class Shield : IEquipment
{
    public void Equip()
    {
        Console.WriteLine("Shield equipped!");
    }

    public void Use()
    {
        Console.WriteLine("Blocking enemy attack!");
    }
}

class Potion : IEquipment
{
    public void Equip()
    {
        Console.WriteLine("Potion selected!");
    }

    public void Use()
    {
        Console.WriteLine("Health restored!");
    }
}

class Program
{
    static void Main()
    {
        bool running = true;

        while (running)
        {
            Console.WriteLine("\n===== EQUIPMENT MENU =====");
            Console.WriteLine("1. Sword");
            Console.WriteLine("2. Shield");
            Console.WriteLine("3. Potion");
            Console.WriteLine("4. Exit");

            Console.Write("Choose equipment: ");
            int choice = Convert.ToInt32(Console.ReadLine());

            IEquipment equipment = null;

            switch (choice)
            {
                case 1:
                    equipment = new Sword();
                    break;

                case 2:
                    equipment = new Shield();
                    break;

                case 3:
                    equipment = new Potion();
                    break;

                case 4:
                    running = false;
                    continue;

                default:
                    Console.WriteLine("Invalid choice!");
                    continue;
            }

            equipment.Equip();
            equipment.Use();
        }
    }
}