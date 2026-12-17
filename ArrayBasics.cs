using System;
class Program
{
    static void Main()
    {
    int[] marks = { 90, 80, 70, 60, 50 };
    Console.WriteLine("Mark 1: " + marks[0]);
    Console.WriteLine("Mark 2: " + marks[1]);
    Console.WriteLine("Mark 3: " + marks[2]);
    Console.WriteLine("Mark 4: " + marks[3]);
    Console.WriteLine("Mark 5: " + marks[4]);
    marks[0] = 95;
    Console.WriteLine("Updated Mark 1: " + marks[0]);
    marks[1] = 85;
    Console.WriteLine("Updated Mark 2: " + marks[1]);
    marks[2] = 75;
    Console.WriteLine("Updated Mark 3: " + marks[2]);
    marks[3] = 65;
    Console.WriteLine("Updated Mark 4: " + marks[3]);
    marks[4] = 55;
    Console.WriteLine("Updated Mark 5: " + marks[4]);
    }
}