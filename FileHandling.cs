using System;
using System.IO;

class StudentManagement
{
    static void Main()
    {
        string path = "students.txt";

        bool running = true;

        while (running)
        {
            Console.WriteLine("\n===== STUDENT RECORD SYSTEM =====");
            Console.WriteLine("1. Add Student");
            Console.WriteLine("2. View Students");
            Console.WriteLine("3. Delete Records");
            Console.WriteLine("4. Exit");

            try
            {
                Console.Write("\nEnter choice: ");
                int choice = Convert.ToInt32(Console.ReadLine());

                switch (choice)
                {
                    case 1:

                        Console.Write("Enter Name: ");
                        string name = Console.ReadLine();

                        Console.Write("Enter Age: ");
                        int age = Convert.ToInt32(Console.ReadLine());

                        Console.Write("Enter Department: ");
                        string department = Console.ReadLine();

                        Console.Write("Enter CGPA: ");
                        double cgpa = Convert.ToDouble(Console.ReadLine());

                        string record =
                            "Name: " + name +
                            "\nAge: " + age +
                            "\nDepartment: " + department +
                            "\nCGPA: " + cgpa +
                            "\n----------------------\n";

                        File.AppendAllText(path, record);

                        Console.WriteLine("Student record saved!");
                        break;

                    case 2:

                        if (File.Exists(path))
                        {
                            string data = File.ReadAllText(path);

                            Console.WriteLine("\n--- Student Records ---");
                            Console.WriteLine(data);
                        }
                        else
                        {
                            Console.WriteLine("No student records found!");
                        }

                        break;

                    case 3:

                        if (File.Exists(path))
                        {
                            File.Delete(path);
                            Console.WriteLine("All records deleted!");
                        }
                        else
                        {
                            Console.WriteLine("No records available!");
                        }

                        break;

                    case 4:

                        running = false;
                        Console.WriteLine("Exiting...");
                        break;

                    default:

                        Console.WriteLine("Invalid choice!");
                        break;
                }
            }
            catch (FormatException)
            {
                Console.WriteLine("Please enter valid numerical input!");
            }
            catch (IOException ex)
            {
                Console.WriteLine("File error: " + ex.Message);
            }
        }
    }
}