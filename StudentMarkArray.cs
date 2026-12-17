using System;
class StudentsRecordTable
{
    static void Main()
    {
        Console.WriteLine("Enter the number of students:");
        int n = Convert.ToInt32(Console.ReadLine());
        Console.WriteLine("enter no of subjects:");
        int m = Convert.ToInt32(Console.ReadLine());
        int[,] marks = new int[n,m];
        for (int i=0; i<n; i++)
        {
            Console.WriteLine("Enter marks for student " + (i+1) + ":");
            for(int j=0;j<m;j++)
            {
                Console.WriteLine("Enter marks for subject " + (j+1) + ":");
                marks[i,j] = Convert.ToInt32(Console.ReadLine());
            }
        }
        Console.WriteLine("Student Marks Table:");
        Console.WriteLine("\n===== STUDENT MARKS TABLE =====");
        for (int i = 0; i < n; i++)
        {
            for (int j = 0; j < m; j++)
            {
                Console.Write(marks[i, j] + "\t");
            }
            Console.WriteLine();
        }
    }
}