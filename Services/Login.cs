using BankSystemEFC.Data.Contexts;
using BankSystemEFC.Models;
using Microsoft.EntityFrameworkCore;

namespace BankSystem.Services
{
    public class Login
    {
        private readonly BankDbContext _context;

        public Login(BankDbContext context)
        {
            _context = context;
        }



        public Account? Authenticate(string code, string password)
        {
            Console.WriteLine("\n=== LOGIN ===");

            var account = _context.Accounts.Include(a => a.Customer).FirstOrDefault(a => a.AccountCode == code);

            if (string.IsNullOrWhiteSpace(code) || string.IsNullOrWhiteSpace(password))
            {
                Console.WriteLine("Account Code and Password cannot be empty.");
                return null;
            }

            if (account != null && account.Password == password)
            {
                Console.WriteLine($"\n Welcome {account.Customer?.Name}! Login successful.");
                return account;
            }
            else
            {
                Console.WriteLine("Invalid ID or Password.");
                return null;
            }
        }
    }
}
