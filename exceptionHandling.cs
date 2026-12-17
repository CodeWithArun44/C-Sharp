using System;

class BankingSystem
{
    static void Main()
    {
        double balance = 10000;
        bool running = true;

        while (running)
        {
            Console.WriteLine("\n===== BANKING SYSTEM =====");
            Console.WriteLine("1. Check Balance");
            Console.WriteLine("2. Deposit");
            Console.WriteLine("3. Withdraw");
            Console.WriteLine("4. Exit");

            try
            {
                Console.Write("\nEnter your choice: ");
                int choice = Convert.ToInt32(Console.ReadLine());

                switch (choice)
                {
                    case 1:
                        Console.WriteLine("Balance: ₹" + balance);
                        break;

                    case 2:
                        Console.Write("Enter deposit amount: ");
                        double deposit = Convert.ToDouble(Console.ReadLine());

                        if (deposit <= 0)
                        {
                            throw new Exception("Invalid deposit amount!");
                        }

                        balance += deposit;

                        Console.WriteLine("Deposit successful!");
                        break;

                    case 3:
                        Console.Write("Enter withdrawal amount: ");
                        double withdraw = Convert.ToDouble(Console.ReadLine());

                        if (withdraw <= 0)
                        {
                            throw new Exception("Invalid withdrawal amount!");
                        }

                        if (withdraw > balance)
                        {
                            throw new Exception("Insufficient balance!");
                        }

                        balance -= withdraw;

                        Console.WriteLine("Withdrawal successful!");
                        break;

                    case 4:
                        running = false;
                        Console.WriteLine("Thank you for using our banking system!");
                        break;

                    default:
                        Console.WriteLine("Invalid menu choice!");
                        break;
                }
            }
            catch (FormatException)
            {
                Console.WriteLine("Please enter a valid number!");
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
            finally
            {
                Console.WriteLine("Transaction process completed.");
            }
        }
    }
}