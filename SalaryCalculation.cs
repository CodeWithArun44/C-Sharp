using System;

class EmployeeSalary
{
    static double CalculateSalary(double salary)
    {
        return salary;
    }

    static double CalculateSalary(double salary, double bonus)
    {
        return salary + bonus;
    }

    static double CalculateSalary(double salary, double bonus, double tax)
    {
        return salary + bonus - tax;
    }

    static void Main()
    {
        Console.Write("Enter Your Salary: ");
        double salary = Convert.ToDouble(Console.ReadLine());

        Console.Write("Enter Your Bonus: ");
        double bonus = Convert.ToDouble(Console.ReadLine());

        Console.Write("Enter Your Tax: ");
        double tax = Convert.ToDouble(Console.ReadLine());

        Console.WriteLine("\n===== EMPLOYEE SALARY =====");

        Console.WriteLine("Salary: " + CalculateSalary(salary));

        Console.WriteLine("Salary with Bonus: " + CalculateSalary(salary, bonus));

        Console.WriteLine("Final Salary: " + CalculateSalary(salary, bonus, tax));
    }
}