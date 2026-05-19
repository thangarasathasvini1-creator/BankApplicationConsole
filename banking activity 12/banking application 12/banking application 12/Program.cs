namespace banking_application_12
{
    internal class Program
    {
        static void Main(string[] args)
        {
            using System;

namespace BankingSystem
    {
        internal class Program
        {
            static void Main(string[] args)
            {
                string accountName = "Kamal";
                double balance = 5000;

                bool running = true;

                
                ShowWelcome();

                while (running)
                {
                    Console.Clear();

                    
                    ShowMenu();

                    Console.Write("Enter your choice: ");
                    string choice = Console.ReadLine() ?? "";

                    Console.WriteLine();

                    switch (choice)
                    {
                        case "1":
                            // Account Details Method
                            ShowAccountDetails(accountName, balance);

                            // Deposit Method
                            balance = Deposit(balance);
                            break;

                        case "2":
                            // Account Details Method
                            ShowAccountDetails(accountName, balance);

                            // Withdrawal Method
                            balance = Withdraw(balance);
                            break;

                        case "3":
                            Console.WriteLine("Thank you for using Banking System!");
                            running = false;
                            break;

                        default:
                            Console.WriteLine("Invalid choice!");
                            break;
                    }

                    // Pause Screen
                    if (running)
                    {
                        Console.WriteLine();
                        Console.WriteLine("Press any key to continue...");
                        Console.ReadKey();
                    }
                }
            }

            
        }
    }
}
  

