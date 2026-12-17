using System;

class Employee
{
    int employeeId;
    string name;
    double basicSalary;
    int experience;
    int rating;

    public Employee(int id, string n, double salary, int exp, int r)
    {
        employeeId = id;
        name = n;
        basicSalary = salary;
        experience = exp;
        rating = r;
    }

    public void CalculateSalary()
    {
        double bonus = 0;

        if (experience > 5)
            bonus += basicSalary * 0.20;
        else if (experience >= 3)
            bonus += basicSalary * 0.10;
        else
            bonus += basicSalary * 0.05;

        if (rating == 5)
            bonus += basicSalary * 0.10;
        else if (rating == 4)
            bonus += basicSalary * 0.05;

        double finalSalary = basicSalary + bonus;

        Console.WriteLine("\n--- Employee Details ---");
        Console.WriteLine("ID: " + employeeId);
        Console.WriteLine("Name: " + name);
        Console.WriteLine("Basic Salary: " + basicSalary);
        Console.WriteLine("Final Salary: " + finalSalary);
    }
}

class Program
{
    static void Main()
    {
        Employee emp = new Employee(101, "Arun", 30000, 6, 5);

        emp.CalculateSalary();
    }
}