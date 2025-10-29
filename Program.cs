using System;
using UserApplication.Business;


namespace UserApplication
{
    class Program
    {
        static void Main()
        {
            UserService service = new UserService();
            int choice;

            do
            {
                Console.Clear();
                Console.WriteLine("===== VEHICLE RENTAL - USER MANAGEMENT =====");
                Console.WriteLine("1. Register");
                Console.WriteLine("2. Login");
                Console.WriteLine("3. Forgot Password");
                Console.WriteLine("4. Exit");
                Console.Write("Choose an option: ");

                if (!int.TryParse(Console.ReadLine(), out choice))
                {
                    Console.WriteLine("Invalid input. Try again.");
                    continue;
                }

                switch (choice)
                {
                    case 1:
                        service.Register();
                        break;

                    case 2:
                        service.Login();
                        break;

                    case 3:
                        service.ForgotPassword();
                        break;

                    case 4:
                        Console.WriteLine("Goodbye!");
                        break;

                    default:
                        Console.WriteLine("Invalid choice.");
                        break;
                }

                Console.WriteLine("\nPress Enter to continue...");
                Console.ReadLine();

            } while (choice != 4);
        }
    }
}
