using System;

class Enemy
{
    public virtual void Attack()
    {
        Console.WriteLine("Enemy attacks!");
    }
}

class Zombie : Enemy
{
    public override void Attack()
    {
        Console.WriteLine("Zombie attacks using its claws!");
    }
}

class Skeleton : Enemy
{
    public override void Attack()
    {
        Console.WriteLine("Skeleton attacks using its sword!");
    }
}

class Dragon : Enemy
{
    public override void Attack()
    {
        Console.WriteLine("Dragon attacks using fire breath!");
    }
}

class Program
{
    static void Main()
    {
        bool running = true;

        while (running)
        {
            Console.WriteLine("\n===== ENEMY COMBAT =====");
            Console.WriteLine("1. Zombie");
            Console.WriteLine("2. Skeleton");
            Console.WriteLine("3. Dragon");
            Console.WriteLine("4. Exit");

            Console.Write("Choose enemy: ");
            int choice = Convert.ToInt32(Console.ReadLine());

            Enemy enemy = null;

            switch (choice)
            {
                case 1:
                    enemy = new Zombie();
                    break;

                case 2:
                    enemy = new Skeleton();
                    break;

                case 3:
                    enemy = new Dragon();
                    break;

                case 4:
                    running = false;
                    break;

                default:
                    Console.WriteLine("Invalid choice!");
                    continue;
            }

            if (enemy != null)
            {
                enemy.Attack();
            }
        }
    }
}