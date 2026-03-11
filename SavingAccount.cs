namespace BankSystem
{
    public class SavingAccount : Account
    {
        public decimal InterestRate { get; set; }
        public SavingAccount(int id, Customer owner,decimal balance, decimal interestRate)
        : base(id, owner, balance)
        {
            InterestRate = interestRate;
        }
        public void ApplyInterest()
        {
            decimal Interest = Balance * InterestRate;
            Deposit(Interest); 
        }
        public override string ToString()
        {
            return base.ToString() + $"Interest Rate: {InterestRate}\n";
        }
    }

}
