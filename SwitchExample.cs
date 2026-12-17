using System;
class SwitchExample
{
    static void Main()
    {
        Console.WriteLine("Enter Number 1:");
        double num1 = Convert.ToDouble(Console.ReadLine());
        Console.WriteLine("Enter Number 2:");
        double num2 = Convert.ToDouble(Console.ReadLine());
        Console.WriteLine("Enter Your Option:");
        Console.WriteLine("1. Addition");
        Console.WriteLine("2. Subtraction");
        Console.WriteLine("3. Multiplication");
        Console.WriteLine("4. Division");
        int option = Convert.ToInt32(Console.ReadLine());
        switch (option)
        {
            case 1:
            Console.WriteLine("Addition: " + (num1 + num2));
            break;
            case 2:
            Console.WriteLine("Subtraction: " + (num1 - num2));
            break;
            case 3:
            Console.WriteLine("Multiplication: " + (num1 * num2));
            break;
            case 4:
            if (num2 != 0)
            {
                Console.WriteLine("Division: " + (num1 / num2));
            }
            else
            {
                Console.WriteLine("Error: Division by zero is not allowed.");
            }
            break;
            default:
            Console.WriteLine("Invalid Option");
            break;
        }
    }
}