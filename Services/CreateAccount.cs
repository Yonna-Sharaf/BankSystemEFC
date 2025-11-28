using BankSystemEFC.Data.Contexts;
using BankSystemEFC.Models;


namespace BankSystemEFC.Services
{
    public class CreateAccount
    {
        private readonly BankDbContext _context;

        public CreateAccount(BankDbContext context)
        {
            _context = context;
        }

        public Account Create()
        {
            Console.WriteLine("\n=== Create New Account ===");

            var customer = CreateCustomer.Creation();


            string password = ReadPassword("\nEnter Password: ");
            decimal balance = ReadBalance("\nEnter Initial Balance: ");

            var account = new Account(balance, customer, password);


            Console.WriteLine($"Account created successfully. Your Account Code is {account.AccountCode}");

            return account;
        }

        private static string ReadPassword(string message)
        {
            while (true)
            {
                Console.Write(message);
                string? input = Console.ReadLine();
                if (!string.IsNullOrWhiteSpace(input))
                    return input.Trim();

                Console.WriteLine("Password cannot be empty.");
            }
        }

        private static decimal ReadBalance(string message)
        {
            while (true)
            {
                Console.Write(message);
                string? input = Console.ReadLine();
                if (decimal.TryParse(input, out decimal val) && val >= 0)
                    return val;

                Console.WriteLine("Invalid balance. Enter a non-negative number.");
            }
        }
    }
}
