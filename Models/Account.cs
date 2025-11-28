
namespace BankSystemEFC.Models
{
    public class Account
    {
        public int Id { get; set; }

        public string AccountCode { get; private set; } = string.Empty;

        public decimal Balance { get; set; }
        public string Password { get; set; } = string.Empty;

        public DateTime? DateOfCreation { get; set; }

        public long CustomerId { get; set; }
        public Customer? Customer { get; set; }

        public Account() { }

        public Account(decimal balance, Customer customer, string password)
        {
            Balance = balance;
            Customer = customer;
            Password = password;
        }
    }
}
