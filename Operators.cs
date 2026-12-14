using System;
class OperatorsTesting
{
    static void Main()
    {
        Console.WriteLine("Enter first number;");
        long firstNumber = Convert.ToInt64(Console.ReadLine());
        Console.WriteLine("Enter your second number:");
        long secondNumber = Convert.ToInt64(Console.ReadLine());
        Console.WriteLine($"Addition :{firstNumber + secondNumber}");
        Console.WriteLine($"Subtraction :{firstNumber - secondNumber}");
        Console.WriteLine($"Multiplication :{firstNumber * secondNumber}");
        Console.WriteLine($"Division :{firstNumber / secondNumber}");
    }
}