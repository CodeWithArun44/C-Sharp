using System;
class Player
{
    void Display(string name, int health)
    {
        Console.WriteLine("Player Name: " + name);
        Console.WriteLine("Player Health: " + health);
    }
    static void Main()
    {
        Player player1 = new Player();
        player1.Display("Arun", 100);
        Player player2 = new Player();
        player2.Display("Kumar", 80);
    }
}