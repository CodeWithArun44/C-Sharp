using System;
using System.Collections.Generic;

class Product
{
    public string name;
    public double price;
    public int quantity;

    public Product(string n, double p, int q)
    {
        name = n;
        price = p;
        quantity = q;
    }

    public void Display()
    {
        Console.WriteLine(
            "Name: " + name +
            " | Price: ₹" + price +
            " | Quantity: " + quantity
        );
    }
}

class Inventory
{
    static Dictionary<int, Product> products =
        new Dictionary<int, Product>();

    static void AddProduct()
    {
        Console.Write("Enter Product ID: ");
        int id = Convert.ToInt32(Console.ReadLine());

        if (products.ContainsKey(id))
        {
            Console.WriteLine("Product already exists!");
            return;
        }

        Console.Write("Enter Name: ");
        string name = Console.ReadLine();

        Console.Write("Enter Price: ");
        double price = Convert.ToDouble(Console.ReadLine());

        Console.Write("Enter Quantity: ");
        int quantity = Convert.ToInt32(Console.ReadLine());

        if (price < 0 || quantity < 0)
        {
            Console.WriteLine("Invalid product details!");
            return;
        }

        products.Add(id, new Product(name, price, quantity));

        Console.WriteLine("Product Added Successfully!");
    }

    static void SearchProduct()
    {
        Console.Write("Enter Product ID: ");
        int id = Convert.ToInt32(Console.ReadLine());

        if (products.ContainsKey(id))
            products[id].Display();
        else
            Console.WriteLine("Product Not Found!");
    }

    static void UpdateQuantity()
    {
        Console.Write("Enter Product ID: ");
        int id = Convert.ToInt32(Console.ReadLine());

        if (products.ContainsKey(id))
        {
            Console.Write("Enter New Quantity: ");
            int quantity = Convert.ToInt32(Console.ReadLine());

            if (quantity >= 0)
            {
                products[id].quantity = quantity;
                Console.WriteLine("Quantity Updated!");
            }
            else
            {
                Console.WriteLine("Invalid Quantity!");
            }
        }
        else
        {
            Console.WriteLine("Product Not Found!");
        }
    }

    static void DisplayProducts()
    {
        foreach (var item in products)
        {
            Console.Write("Product ID: " + item.Key + " | ");
            item.Value.Display();
        }
    }

    static void Main()
    {
        bool running = true;

        while (running)
        {
            Console.WriteLine("\n1. Add Product");
            Console.WriteLine("2. Search Product");
            Console.WriteLine("3. Update Quantity");
            Console.WriteLine("4. Display Products");
            Console.WriteLine("5. Exit");

            int choice = Convert.ToInt32(Console.ReadLine());

            switch (choice)
            {
                case 1:
                    AddProduct();
                    break;

                case 2:
                    SearchProduct();
                    break;

                case 3:
                    UpdateQuantity();
                    break;

                case 4:
                    DisplayProducts();
                    break;

                case 5:
                    running = false;
                    break;

                default:
                    Console.WriteLine("Invalid Choice!");
                    break;
            }
        }
    }
}