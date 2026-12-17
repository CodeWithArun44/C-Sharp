using System;

class Wallet
{
    // Private field
    private double balance = 5000;

    // Deposit Method
    public void Deposit(double amount)
    {
        if (amount > 0)
        {
            balance += amount;
            Console.WriteLine("Deposit successful!");
        }
        else
        {
            Console.WriteLine("Invalid deposit amount!");
        }
    }

    // Withdraw Method
    public void Withdraw(double amount)
    {
        if (amount <= 0)
        {
            Console.WriteLine("Invalid withdrawal amount!");
        }
        else if (amount > balance)
        {
            Console.WriteLine("Insufficient balance!");
        }
        else
        {
            balance -= amount;
            Console.WriteLine("Withdrawal successful!");
        }
    }

    // Display Balance
    public void DisplayBalance()
    {
        Console.WriteLine("Available Balance: ₹" + balance);
    }

    static void Main()
    {
        Wallet myWallet = new Wallet();

        myWallet.DisplayBalance();

        myWallet.Deposit(2000);
        myWallet.DisplayBalance();

        myWallet.Withdraw(1500);
        myWallet.DisplayBalance();

        myWallet.Withdraw(10000);
        myWallet.DisplayBalance();
    }
}