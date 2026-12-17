using System;

class StudentAnalysis
{
    static void Main()
    {
        int[] marks = new int[5];

        int total = 0;
        int highest = 0;
        int lowest = 100;

        bool failed = false;

        for (int i = 0; i < marks.Length; i++)
        {
            Console.Write("Enter subject " + (i + 1) + " marks: ");

            marks[i] = Convert.ToInt32(Console.ReadLine());

            if (marks[i] < 0 || marks[i] > 100)
            {
                Console.WriteLine("Invalid marks!");
                return;
            }

            total += marks[i];

            if (marks[i] > highest)
                highest = marks[i];

            if (marks[i] < lowest)
                lowest = marks[i];

            if (marks[i] < 35)
                failed = true;
        }

        double average = total / 5.0;

        string grade;

        if (failed)
            grade = "Fail";
        else if (average >= 90)
            grade = "A";
        else if (average >= 75)
            grade = "B";
        else if (average >= 60)
            grade = "C";
        else
            grade = "D";

        Console.WriteLine("\n--- Student Result ---");
        Console.WriteLine("Total: " + total);
        Console.WriteLine("Average: " + average);
        Console.WriteLine("Highest: " + highest);
        Console.WriteLine("Lowest: " + lowest);
        Console.WriteLine("Grade: " + grade);
    }
}