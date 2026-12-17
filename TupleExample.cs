using System;

class StudentManagement
{
    static void Main()
    {
        // Creating a student tuple
        var student = (
            Name: "Arun",
            Age: 21,
            Department: "CSE",
            CGPA: 8.5
        );

        bool running = true;

        while (running)
        {
            Console.WriteLine("\n===== STUDENT MANAGEMENT =====");
            Console.WriteLine("1. Display Student Details");
            Console.WriteLine("2. Update Student Name");
            Console.WriteLine("3. Update Student Age");
            Console.WriteLine("4. Update Department");
            Console.WriteLine("5. Update CGPA");
            Console.WriteLine("6. Exit");

            Console.Write("\nEnter your choice: ");
            int choice = Convert.ToInt32(Console.ReadLine());

            switch (choice)
            {
                case 1:
                    Console.WriteLine("\n--- Student Details ---");
                    Console.WriteLine("Name: " + student.Name);
                    Console.WriteLine("Age: " + student.Age);
                    Console.WriteLine("Department: " + student.Department);
                    Console.WriteLine("CGPA: " + student.CGPA);
                    break;

                case 2:
                    Console.Write("Enter new name: ");
                    string newName = Console.ReadLine();

                    student.Name = newName;
                    Console.WriteLine("Name updated successfully!");
                    break;

                case 3:
                    Console.Write("Enter new age: ");
                    student.Age = Convert.ToInt32(Console.ReadLine());

                    Console.WriteLine("Age updated successfully!");
                    break;

                case 4:
                    Console.Write("Enter new department: ");
                    student.Department = Console.ReadLine();

                    Console.WriteLine("Department updated successfully!");
                    break;

                case 5:
                    Console.Write("Enter new CGPA: ");
                    student.CGPA = Convert.ToDouble(Console.ReadLine());

                    Console.WriteLine("CGPA updated successfully!");
                    break;

                case 6:
                    Console.WriteLine("Exiting Student Management System...");
                    running = false;
                    break;

                default:
                    Console.WriteLine("Invalid choice!");
                    break;
            }
        }
    }
}