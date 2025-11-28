using BankSystemEFC.Models;

namespace BankSystemEFC.Models
{
    public class Customer
    {
        public string Name { get; set; } = string.Empty;
        public long ID { get; set; }
        public int Age { get; set; }
        public string Address { get; set; } = string.Empty;

        public ICollection<Account> Accounts { get; set; } = new List<Account>();
    }
}
