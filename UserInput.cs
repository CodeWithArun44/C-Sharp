using System;
class StudentRegistrationForm
{
    static void Main()
    {
        Console.WriteLine("Enter your name:");
        string name = Console.ReadLine();
        Console.WriteLine("Enter your Register Number:");
        long regNo = Convert.ToInt64(Console.ReadLine());
        Console.WriteLine("Enter your age:");
        int age = Convert.ToInt32(Console.ReadLine());
        Console.WriteLine("Enter your Department:");
        string department = Console.ReadLine();
        Console.WriteLine("Enter your CGPA:");
        double cgpa = Convert.ToDouble(Console.ReadLine());

        Console.WriteLine("\n--- Student Registration Details ---");
        Console.WriteLine("Name: " + name);
        Console.WriteLine("Register Number: " + regNo);
        Console.WriteLine("Age: " + age);
        Console.WriteLine("Department: " + department);
        Console.WriteLine("CGPA: " + cgpa);
    }
}