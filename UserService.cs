using System;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using UserApplication.Data;
using UserApplication.Models;

namespace UserApplication.Business
{
    public class UserService
    {
        private readonly UserRepository _repository = new UserRepository();

        public void Register()
        {
            Console.WriteLine("\n--- USER REGISTRATION ---");
            Console.Write("Enter Name: ");
            string name = Console.ReadLine();

            Console.Write("Enter Username: ");
            string username = Console.ReadLine();

            Console.Write("Enter Email: ");
            string email = Console.ReadLine();

            Console.Write("Enter Password: ");
            string password = ReadMaskedPassword();

            var users = _repository.GetAllUsers();
            if (users.Any(u => u.Email.Equals(email, StringComparison.OrdinalIgnoreCase)))
            {
                Console.WriteLine("Email already registered.");
                return;
            }

            string encryptedPassword = EncryptPassword(password);
            var newUser = new User(name, username, email, encryptedPassword);
            _repository.AddUser(newUser);

            Console.WriteLine("\nRegistration successful!");
        }

        public void Login()
        {
            Console.WriteLine("\n--- USER LOGIN ---");
            Console.Write("Enter Email: ");
            string email = Console.ReadLine();

            Console.Write("Enter Password: ");
            string password = ReadMaskedPassword();

            var users = _repository.GetAllUsers();
            var user = users.FirstOrDefault(u => u.Email.Equals(email, StringComparison.OrdinalIgnoreCase));

            if (user == null)
            {
                Console.WriteLine("No account found for this email.");
                return;
            }

            string encrypted = EncryptPassword(password);
            if (user.EncryptedPassword == encrypted)
                Console.WriteLine($"\nWelcome back, {user.Name}!");
            else
                Console.WriteLine("\nInvalid password. Try again.");
        }

        public void ForgotPassword()
        {
            Console.WriteLine("\n--- FORGOT PASSWORD ---");
            Console.Write("Enter registered Email: ");
            string email = Console.ReadLine();

            var users = _repository.GetAllUsers();
            var user = users.FirstOrDefault(u => u.Email.Equals(email, StringComparison.OrdinalIgnoreCase));

            if (user == null)
            {
                Console.WriteLine("Email not registered.");
                return;
            }

            Console.Write("Enter new password: ");
            string newPassword = ReadMaskedPassword();
            user.EncryptedPassword = EncryptPassword(newPassword);
            _repository.UpdateUser(user);

            Console.WriteLine("\nPassword updated successfully.");
        }

        // Password masking
        public static string ReadMaskedPassword()
        {
            StringBuilder password = new StringBuilder();
            ConsoleKeyInfo key;

            while ((key = Console.ReadKey(true)).Key != ConsoleKey.Enter)
            {
                if (key.Key == ConsoleKey.Backspace && password.Length > 0)
                {
                    password.Remove(password.Length - 1, 1);
                    Console.Write("\b \b");
                }
                else if (!char.IsControl(key.KeyChar))
                {
                    password.Append(key.KeyChar);
                    Console.Write("*");
                }
            }
            return password.ToString();
        }

        // Encrypt password using SHA256
        private string EncryptPassword(string password)
        {
            using (SHA256 sha256 = SHA256.Create())
            {
                byte[] bytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(password));
                StringBuilder sb = new StringBuilder();
                foreach (byte b in bytes)
                    sb.Append(b.ToString("x2"));
                return sb.ToString();
            }
        }
    }
}
