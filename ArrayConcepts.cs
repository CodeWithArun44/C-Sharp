using System;
class ArrayLoops
{
    static void Main()
    {
        Console.WriteLine("Enter the size of the array:");
        int size = Convert.ToInt32(Console.ReadLine());
        int[] numbers = new int[size];
        Console.WriteLine("Enter the elements of the array:");
        for (int i=0; i<size; i++)
        {
            numbers[i] = Convert.ToInt32(Console.ReadLine());
        }
        Console.WriteLine("The elements of the array are:");
        for (int i=0; i<size; i++)
        {
            Console.WriteLine(numbers[i]);
        }
        int sum = 0;
        for (int j=0; j<size; j++)
        {
            sum += numbers[j];
        }
        Console.WriteLine("The sum of the elements is:" + sum);
        Console.WriteLine("The average of the elements is:" + (sum / (double)size));
    }
}