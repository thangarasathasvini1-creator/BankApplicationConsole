using System.Net.Http.Headers;

namespace panking_application2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");


            Console.WriteLine("=== Banking Menu ===");
            Console.WriteLine("1. View Account");
            Console.WriteLine("2. Check Balance");
            Console.WriteLine("3. Deposit");
            Console.WriteLine("4. Withdraw");
            Console.WriteLine("5. Exit");

            Console.Write("Choose an option: ");


            int choice = Convert.ToInt32(Console.ReadLine());


            if (choice == 1)
            {
                Console.WriteLine("Viewing Account");
            }
            else if (choice == 2)
            {
                Console.WriteLine("Checking Balance");
            }
            else if (choice == 3)
            {
                Console.WriteLine("Depositing Money");
            }
            else if (choice == 4)
            {
                Console.WriteLine("Withdrawing Money");
            }
            else if (choice == 5)
            {
                Console.WriteLine("Exiting Application");
            }
            else
            {
                Console.WriteLine("Invalid Option"); 

                
            }

            if (choice == 1)
            {
                Console.WriteLine("Account Name: Thasvini");
                Console.WriteLine("Account Number: 757575");
            }

            if (choice == 2)
            {
                Console.WriteLine("Account balance: 25000");
            }

            if (choice == 3)
            {
                Console.WriteLine("Enter ammount to deposit: ");
                double amount = Convert.ToDouble(Console.ReadLine());
                Console.WriteLine("deposited: " + amount);
            }

            if (choice == 4)
            {
                Console.WriteLine("Enter amount to withdrawal: ");
                double amount = Convert.ToDouble(Console.ReadLine());
                Console.WriteLine("withdrawal: " + amount);

            }

            else
            {
                Console.WriteLine("invalid option! please try again");
            }

           switch (choice)
            {
                case 1:
                    Console.WriteLine("Account Details");
                    break;

                case 2:
                    Console.WriteLine("Balance");
                    break ;

                case 3:
                    Console.WriteLine("Deposit");
                    break;

                case 4:
                    Console.WriteLine("Withdraw");
                    break ;

                case 5:
                    Console.WriteLine("Exit");
                    break ;

                default:
                    Console.WriteLine("Invalid Option");
                    break;

            }





            









        }
    }
}
