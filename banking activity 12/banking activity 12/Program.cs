namespace banking_activity_12
{
    internal class Program
    {
        static void Main(string[] args)
        {


            bool running = true;

            while (running)

            {

                Console.Clear();


                Console.WriteLine("===== MENU =====");
                Console.WriteLine("1. Say Hello");
                Console.WriteLine("2. Show Time");
                Console.WriteLine("3. Exit");
                Console.Write("Enter your choice: ");

                string choice = Console.ReadLine();

                Console.WriteLine();


                switch (choice)
                {
                    case "1":
                        Console.WriteLine("Hello, User!");
                        break;

                    case "2":
                        Console.WriteLine("Current Time: " + DateTime.Now);
                        break;

                    case "3":
                        Console.WriteLine("Exiting program...");
                        running = false;
                        break;

                    default:
                        Console.WriteLine("Invalid choice!");
                        break;
                }


                if (running)
                {
                    Console.WriteLine();
                    Console.WriteLine("Press any key to return to menu...");
                    Console.ReadKey();



                }
            }
        }

    }
}