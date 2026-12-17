using System;

enum GameState
{
    MainMenu = 1,
    Playing = 2,
    Paused = 3,
    Settings = 4,
    GameOver = 5,
    Exit = 6
}

class GameManagement
{
    static void Main()
    {
        GameState currentState = GameState.MainMenu;

        bool running = true;

        while (running)
        {
            Console.WriteLine("\n===== GAME MANAGEMENT SYSTEM =====");
            Console.WriteLine("1. Main Menu");
            Console.WriteLine("2. Start Game");
            Console.WriteLine("3. Pause Game");
            Console.WriteLine("4. Settings");
            Console.WriteLine("5. Game Over");
            Console.WriteLine("6. Exit");

            Console.Write("\nEnter your choice: ");

            int choice = Convert.ToInt32(Console.ReadLine());

            if (Enum.IsDefined(typeof(GameState), choice))
            {
                currentState = (GameState)choice;

                Console.WriteLine("\nCurrent Game State: " + currentState);

                switch (currentState)
                {
                    case GameState.MainMenu:
                        Console.WriteLine("Welcome to the Main Menu!");
                        break;

                    case GameState.Playing:
                        Console.WriteLine("Game Started! Enjoy playing.");
                        break;

                    case GameState.Paused:
                        Console.WriteLine("Game Paused. Take a break!");
                        break;

                    case GameState.Settings:
                        Console.WriteLine("Opening Game Settings...");
                        break;

                    case GameState.GameOver:
                        Console.WriteLine("Game Over! Better luck next time.");
                        break;

                    case GameState.Exit:
                        Console.WriteLine("Exiting Game...");
                        running = false;
                        break;
                }
            }
            else
            {
                Console.WriteLine("Invalid choice! Try again.");
            }
        }
    }
}