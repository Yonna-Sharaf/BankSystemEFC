using BankSystemEFC.Models;

namespace BankSystemEFC.Services
{
    public static class CreateCustomer
    {
        public static Customer Creation()
        {
            var customer = new Customer();

            customer.Name = ReadName("Enter your Name: ");
            customer.ID = ReadNationalID("\nEnter your National Number (14 digits): ");
            customer.Age = ReadAge("\nEnter your Age: ");

            Console.Write("\nEnter your Address: ");
            customer.Address = Console.ReadLine() ?? string.Empty;

            return customer;
        }

        private static string ReadName(string message)
        {
            while (true)
            {
                Console.Write(message);
                string? input = Console.ReadLine();

                if (!string.IsNullOrWhiteSpace(input))
                    return input.Trim();

                Console.WriteLine("\nInvalid name! Please try again.");
            }
        }

        private static int ReadAge(string message)
        {
            while (true)
            {
                Console.Write(message);
                string? input = Console.ReadLine();

                if (int.TryParse(input, out int age) && age > 0 && age < 120)
                    return age;

                Console.WriteLine("\nInvalid age! Please enter a number from 1 to 120.");
            }
        }

        private static long ReadNationalID(string message)
        {
            while (true)
            {
                Console.Write(message);
                string? input = Console.ReadLine();

                if (input != null && input.Length == 14 && long.TryParse(input, out long id))
                    return id;

                Console.WriteLine("\nNational ID must be exactly 14 digits (numbers only).");
            }
        }
    }
}
