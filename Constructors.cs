using System;

class Employee
{
    string name;
    int employeeId;
    double salary;

    // Constructor
    public Employee(string name, int employeeId, double salary)
    {
        this.name = name;
        this.employeeId = employeeId;
        this.salary = salary;
    }

    // Display Method
    public void Display()
    {
        Console.WriteLine("\n--- Employee Details ---");
        Console.WriteLine("Employee Name: " + name);
        Console.WriteLine("Employee ID: " + employeeId);
        Console.WriteLine("Employee Salary: " + salary);
    }

    static void Main(string[] args)
    {
        Console.Write("Enter Name: ");
        string name = Console.ReadLine();

        Console.Write("Enter Employee ID: ");
        int employeeId = Convert.ToInt32(Console.ReadLine());

        Console.Write("Enter Salary: ");
        double salary = Convert.ToDouble(Console.ReadLine());

        // Creating object using constructor
        Employee employee = new Employee(name, employeeId, salary);

        employee.Display();
    }
}