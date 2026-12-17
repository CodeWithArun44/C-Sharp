using System;
using System.Collections.Generic;

class StudentManagement
{
    static void Main()
    {
        Dictionary<string, int> students = new Dictionary<string, int>();

        bool running = true;

        while (running)
        {
            Console.WriteLine("\n===== STUDENT MARKS MANAGEMENT =====");
            Console.WriteLine("1. Add Student");
            Console.WriteLine("2. Update Student Marks");
            Console.WriteLine("3. Search Student");
            Console.WriteLine("4. Remove Student");
            Console.WriteLine("5. Display All Students");
            Console.WriteLine("6. Exit");

            Console.Write("\nEnter your choice: ");
            int choice = Convert.ToInt32(Console.ReadLine());

            switch (choice)
            {
                case 1:
                    Console.Write("Enter student name: ");
                    string name = Console.ReadLine();

                    if (students.ContainsKey(name))
                    {
                        Console.WriteLine("Student already exists!");
                    }
                    else
                    {
                        Console.Write("Enter marks: ");
                        int marks = Convert.ToInt32(Console.ReadLine());

                        students.Add(name, marks);
                        Console.WriteLine("Student added successfully!");
                    }
                    break;

                case 2:
                    Console.Write("Enter student name: ");
                    string updateName = Console.ReadLine();

                    if (students.ContainsKey(updateName))
                    {
                        Console.Write("Enter updated marks: ");
                        students[updateName] = Convert.ToInt32(Console.ReadLine());

                        Console.WriteLine("Marks updated successfully!");
                    }
                    else
                    {
                        Console.WriteLine("Student not found!");
                    }
                    break;

                case 3:
                    Console.Write("Enter student name to search: ");
                    string searchName = Console.ReadLine();

                    if (students.ContainsKey(searchName))
                    {
                        Console.WriteLine("Student: " + searchName);
                        Console.WriteLine("Marks: " + students[searchName]);
                    }
                    else
                    {
                        Console.WriteLine("Student not found!");
                    }
                    break;

                case 4:
                    Console.Write("Enter student name to remove: ");
                    string removeName = Console.ReadLine();

                    if (students.Remove(removeName))
                    {
                        Console.WriteLine("Student removed successfully!");
                    }
                    else
                    {
                        Console.WriteLine("Student not found!");
                    }
                    break;

                case 5:
                    Console.WriteLine("\n--- Student Records ---");

                    foreach (var student in students)
                    {
                        Console.WriteLine(student.Key + " : " + student.Value);
                    }
                    break;

                case 6:
                    Console.WriteLine("Exiting...");
                    running = false;
                    break;

                default:
                    Console.WriteLine("Invalid choice!");
                    break;
            }
        }
    }
}