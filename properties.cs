using System;

class Player
{
    private int health = 100;

    public int Health
    {
        get
        {
            return health;
        }

        set
        {
            if (value >= 0 && value <= 100)
            {
                health = value;
                Console.WriteLine("Health updated successfully!");
            }
            else
            {
                Console.WriteLine("Health must be between 0 and 100!");
            }
        }
    }

    public void DisplayHealth()
    {
        Console.WriteLine("Current Player Health: " + Health);
    }
}

class Program
{
    static void Main()
    {
        Player player = new Player();

        bool running = true;

        while (running)
        {
            Console.WriteLine("\n===== PLAYER HEALTH SYSTEM =====");
            Console.WriteLine("1. Display Health");
            Console.WriteLine("2. Update Health");
            Console.WriteLine("3. Exit");

            Console.Write("Enter choice: ");
            int choice = Convert.ToInt32(Console.ReadLine());

            switch (choice)
            {
                case 1:
                    player.DisplayHealth();
                    break;

                case 2:
                    Console.Write("Enter new health: ");
                    int newHealth = Convert.ToInt32(Console.ReadLine());

                    player.Health = newHealth;
                    break;

                case 3:
                    running = false;
                    Console.WriteLine("Exiting...");
                    break;

                default:
                    Console.WriteLine("Invalid choice!");
                    break;
            }
        }
    }
}