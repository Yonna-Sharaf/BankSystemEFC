using BankSystemEFC.Data.Contexts;
using BankSystemEFC.Models;
using BankSystem.Services;
using BankSystemEFC.Services;
using Microsoft.EntityFrameworkCore;

namespace BankSystem
{
    internal class Program
    {
        static void Main(string[] args)
        {
            using var context = new BankDbContext();
            context.Database.Migrate();

            var bankingOperations = new BankingOperations(context);
            var createAccount = new CreateAccount(context);
            var login = new Login(context);

            Account? loggedInAccount = null;

            while (true)
            {
                Console.WriteLine("\n=== Welcome to El-Youmn Bank System ===");
                Console.WriteLine("1. Create Account");
                Console.WriteLine("2. Login");
                Console.WriteLine("3. Exit");
                Console.Write("Select an option: ");

                string? choice = Console.ReadLine();
                Console.Clear();

                if (choice == "1")
                {
                    var newAccount = createAccount.Create();
                    bankingOperations.AddAccount(newAccount);
                    continue;
                }

                if (choice == "2")
                {
                    Console.Write("Enter Account Code: ");
                    string? code = Console.ReadLine();
                    Console.Write("Enter Password: ");
                    string? password = Console.ReadLine();

                    loggedInAccount = login.Authenticate(code ?? string.Empty, password ?? string.Empty);

                    if (loggedInAccount == null)
                    {
                        Console.WriteLine("Login failed. Try again.");
                        continue;
                    }
                }

                if (choice == "3")
                {
                    Console.WriteLine("Goodbye!");
                    return;
                }

                // After login
                while (loggedInAccount != null)
                {
                    Console.WriteLine("\n=== Account Operations ===");
                    Console.WriteLine("1. Deposit");
                    Console.WriteLine("2. Withdraw");
                    Console.WriteLine("3. Transfer");
                    Console.WriteLine("4. Show Balance");
                    Console.WriteLine("5. Logout");
                    Console.Write("Select an option: ");

                    string? option = Console.ReadLine();
                    Console.Clear();

                    if (option == "1")
                    {
                        Console.Write("Enter Deposit Amount: ");
                        if (decimal.TryParse(Console.ReadLine(), out var amount))
                        {
                            bankingOperations.Deposit(loggedInAccount.AccountCode, amount);
                            loggedInAccount = bankingOperations.FindAccount(loggedInAccount.AccountCode);
                        }
                        else Console.WriteLine("Invalid amount.");
                    }
                    else if (option == "2")
                    {
                        Console.Write("Enter Withdraw Amount: ");
                        if (decimal.TryParse(Console.ReadLine(), out var amount))
                        {
                            bankingOperations.Withdraw(loggedInAccount.AccountCode, amount);
                            loggedInAccount = bankingOperations.FindAccount(loggedInAccount.AccountCode);
                        }
                        else Console.WriteLine("Invalid amount.");
                    }
                    else if (option == "3")
                    {
                        Console.Write("Receiver Account Code: ");
                        string? toCode = Console.ReadLine();
                        Console.Write("Amount: ");
                        if (decimal.TryParse(Console.ReadLine(), out var amount))
                        {
                            bankingOperations.BankTransfers(loggedInAccount.AccountCode, toCode ?? string.Empty, amount);
                            loggedInAccount = bankingOperations.FindAccount(loggedInAccount.AccountCode);
                        }
                        else Console.WriteLine("Invalid amount.");
                    }
                    else if (option == "4")
                    {
                        Console.WriteLine($"Balance: {loggedInAccount.Balance}");
                    }
                    else if (option == "5")
                    {
                        Console.WriteLine("Logged out.");
                        loggedInAccount = null;
                    }
                    else Console.WriteLine("Invalid option.");
                }
            }
        }
    }
}
