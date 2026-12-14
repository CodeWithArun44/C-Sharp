using System;
class ElectricityBillCalculator
{
    static void Main()
    {
        Console.WriteLine("Enter your name:");
        string name = Console.ReadLine();
        Console.WriteLine("Enter your id:");
        long id = Convert.ToInt64(Console.ReadLine());
        Console.WriteLine("Enter your age");
        int age = Convert.ToInt32(Console.ReadLine());
        Console.WriteLine("enter your address");
        string address = Console.ReadLine();
        Console.WriteLine("Enter your electricity consumption");
        double consumption = Convert.ToDouble(Console.ReadLine());
        Console.WriteLine("Enter the rate per unit:");
        const double ratePerUnit = 8;
        Console.WriteLine("Enter the fixed charge:");
        const double fixedCharge = 50;
        Console.WriteLine("Enter the tax percentage:");
        const double taxPercentage = 0.05;
        double totalBill = (consumption * ratePerUnit) + fixedCharge;
        double taxAmount = totalBill * taxPercentage;
        double finalBill = totalBill + taxAmount;
        Console.WriteLine($"Electricity Bill for {name} (ID: {id}, Age: {age}, Address: {address}):");
        Console.WriteLine($"Consumption: {consumption} units");
        Console.WriteLine($"Rate per unit: {ratePerUnit}");
        Console.WriteLine($"Fixed charge: {fixedCharge}");
        Console.WriteLine($"Total bill before tax: {totalBill}");
        Console.WriteLine($"Tax amount: {taxAmount}");
        Console.WriteLine($"Final bill amount: {finalBill}");
    }
}