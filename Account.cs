using System.Buffers;

namespace BankSystem
{
    public abstract class Account
    {
        public int Id { get; set; }
        public Customer Owner {get ; set;}
        public decimal Balance { get; protected set; }
        public Account(int id, Customer owner, decimal balance)
        {
            Id = id;
            Owner = owner;
            Balance = balance;
        }
        public void Deposit(decimal amount)
        {
            if (amount > 0)
            {
                Balance += amount;
            }
        }
        public virtual void WithDraw(decimal amount)
        {
            if (amount > 0 || amount <= Balance)
            {
               Balance -= amount;
            }
            else
            {
                Console.WriteLine("Invalid amount !");
            }
        }
        public override string ToString()
        {
            return $"Id: {Id} | Owner: {Owner.FullName()}Balance: {Balance}, ";
        }
    }
}
