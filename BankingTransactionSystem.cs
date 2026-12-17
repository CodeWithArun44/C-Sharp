using System;

class BankAccount
{
    private double balance = 10000;

    public void CheckBalance()
    {
        Console.WriteLine("Available Balance: ₹" + balance);
    }

    public void Deposit(double amount)
    {
        if (amount > 0)
        {
            balance += amount;
            Console.WriteLine("Deposit Successful!");
        }
        else
        {
            Console.WriteLine("Invalid Amount!");
        }
    }

    public void Withdraw(double amount)
    {
        if (amount <= 0)
            Console.WriteLine("Invalid Amount!");
        else if (amount > balance)
            Console.WriteLine("Insufficient Balance!");
        else
        {
            balance -= amount;
            Console.WriteLine("Withdrawal Successful!");
        }
    }
}

class Program
{
    static void Main()
    {
        BankAccount account = new BankAccount();

        bool running = true;

        while (running)
        {
            Console.WriteLine("\n1. Check Balance");
            Console.WriteLine("2. Deposit");
            Console.WriteLine("3. Withdraw");
            Console.WriteLine("4. Exit");

            try
            {
                Console.Write("Enter choice: ");
                int choice = Convert.ToInt32(Console.ReadLine());

                switch (choice)
                {
                    case 1:
                        account.CheckBalance();
                        break;

                    case 2:
                        Console.Write("Enter amount: ");
                        double deposit = Convert.ToDouble(Console.ReadLine());
                        account.Deposit(deposit);
                        break;

                    case 3:
                        Console.Write("Enter amount: ");
                        double withdraw = Convert.ToDouble(Console.ReadLine());
                        account.Withdraw(withdraw);
                        break;

                    case 4:
                        running = false;
                        break;

                    default:
                        Console.WriteLine("Invalid Choice!");
                        break;
                }
            }
            catch (FormatException)
            {
                Console.WriteLine("Enter valid numerical input!");
            }
        }
    }
}