using BankSystemEFC.Data.Contexts;
using BankSystemEFC.Models;
using Microsoft.EntityFrameworkCore;

namespace BankSystemEFC.Services
{
    public class BankingOperations
    {
        private readonly BankDbContext _context;

        public BankingOperations(BankDbContext context)
        {
            _context = context;
        }

        // --------------------- Add Account ---------------------
        public Account AddAccount(Account account)
        {
            if (account.Customer != null && account.Customer.ID != 0)
            {
                var existing = _context.Customers
                    .FirstOrDefault(c => c.ID == account.Customer.ID);

                if (existing != null)
                {
                    account.Customer = existing;
                    account.CustomerId = existing.ID;
                }
                else
                {
                    _context.Customers.Add(account.Customer);
                }
            }

            _context.Accounts.Add(account);
            _context.SaveChanges();
            Console.WriteLine($"Account Created Successfully. {account.AccountCode}");
            return account;
        }


        // --------------------- Find Account ---------------------
        public Account? FindAccount(string accountCode)
        {
            if (string.IsNullOrEmpty(accountCode)) return null;

            return _context
                    .Accounts
                    .Include(a => a.Customer)
                    .FirstOrDefault(a => a.AccountCode == accountCode);
        }

        // --------------------- Deposit ---------------------
        public void Deposit(string accountCode, decimal amount)
        {
            var account = FindAccount(accountCode);

            if (account == null)
            {
                Console.WriteLine("Account not found.");
                return;
            }

            if (amount <= 0)
            {
                Console.WriteLine("Amount must be greater than zero.");
                return;
            }

            account.Balance += amount;
            _context.SaveChanges();

            Console.WriteLine($"Deposit Successful! New Balance: {account.Balance}");
        }

        // --------------------- Withdraw ---------------------
        public void Withdraw(string accountCode, decimal amount)
        {
            var account = FindAccount(accountCode);

            if (account == null)
            {
                Console.WriteLine("Account not found.");
                return;
            }

            if (amount <= 0)
            {
                Console.WriteLine("Invalid amount.");
                return;
            }

            if (account.Balance < amount)
            {
                Console.WriteLine("Insufficient balance.");
                return;
            }

            account.Balance -= amount;
            _context.SaveChanges();

            Console.WriteLine($"Withdraw Successful! New Balance: {account.Balance}");
        }

        // --------------------- Bank Transfer ---------------------
        public void BankTransfers(string senderCode, string receiverCode, decimal amount)
        {
            var sender = FindAccount(senderCode);
            var receiver = FindAccount(receiverCode);

            if (sender == null || receiver == null)
            {
                Console.WriteLine("One or both accounts not found.");
                return;
            }

            if (amount <= 0)
            {
                Console.WriteLine("Invalid transfer amount.");
                return;
            }

            if (sender.Balance < amount)
            {
                Console.WriteLine("Sender does not have enough balance.");
                return;
            }

            using var transaction = _context.Database.BeginTransaction();

            try
            {
                sender.Balance -= amount;
                receiver.Balance += amount;

                _context.SaveChanges();
                transaction.Commit();

                Console.WriteLine("Transfer successful.");
                Console.WriteLine($"Your New Balance: {sender.Balance}");
            }
            catch
            {
                transaction.Rollback();
                Console.WriteLine("Transfer failed due to an internal error.");
            }
        }

        // --------------------- Display All Accounts ---------------------
        public void DisplayAll()
        {
            Console.WriteLine("\n=== All Accounts ===");

            var accounts = _context.Accounts.Include(a => a.Customer).ToList();

            if (!accounts.Any())
            {
                Console.WriteLine("No accounts exist yet.");
                return;
            }

            foreach (var account in accounts)
            {
                Console.WriteLine($"\n-----------------------");
                Console.WriteLine($"Account Code : {account.AccountCode}");
                Console.WriteLine($"Customer Name: {account.Customer?.Name}");
                Console.WriteLine($"Balance      : {account.Balance}");
            }
            Console.WriteLine("-----------------------");
        }
    }
}
