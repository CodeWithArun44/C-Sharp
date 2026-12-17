using System;

class OverloadingExample
{
    // Rectangle
    public void CalculateArea(int length, int width)
    {
        int area = length * width;
        Console.WriteLine("Area of Rectangle: " + area);
    }

    // Circle
    public void CalculateArea(int radius)
    {
        double area = Math.PI * radius * radius;
        Console.WriteLine("Area of Circle: " + area);
    }

    // Square
    public void CalculateArea(double side)
    {
        double area = side * side;
        Console.WriteLine("Area of Square: " + area);
    }

    static void Main()
    {
        OverloadingExample obj = new OverloadingExample();

        obj.CalculateArea(10, 20);
        obj.CalculateArea(5);
        obj.CalculateArea(8.0);
    }
}