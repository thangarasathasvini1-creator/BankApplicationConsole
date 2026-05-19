using System.ComponentModel.Design;

namespace banking_application_11
{
    internal class Program
    {
        static void Main(string[] args)
        {
            /*
             double balance = 50000;

             Console.WriteLine("Enter  deposit amount :");
             double deposit = Convert.ToDouble(Console.ReadLine());

             if (deposit > 0)
             {
                 balance += deposit;
                 Console.WriteLine("updated balance: " + balance);
             }
             else
             {
                 Console.WriteLine("invalid deposit amount!");
             }
             */

            double balance = 60000;

            Console.Write(" Enter withdrawal amount: ");
            double withdrawAmount = Convert.ToDouble(Console.ReadLine());



            if (withdrawAmount > balance)
            {
                Console.WriteLine("Insufficient balance.");

            }
            else if (withdrawAmount > 0)
            {
                balance -= withdrawAmount;
                Console.WriteLine("Withdrawal successful1");
                Console.WriteLine("Remaining balance: " + balance);
            }


            else
            {
                Console.WriteLine("Invalid withdrawal amount");
            }

            








            }
    }
}
