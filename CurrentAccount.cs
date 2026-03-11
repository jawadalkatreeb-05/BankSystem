namespace BankSystem
{
    public class CurrentAccount : Account
    {
        public decimal OverDraftLimit { get; protected set; }
        public CurrentAccount(int id, Customer owner, decimal balance, decimal overdraftlimit) : base(id, owner, balance)
        {
            OverDraftLimit = overdraftlimit;
        }
        public override void WithDraw(decimal amount)
        {    
            if( amount > (Balance + OverDraftLimit) )
            {
                throw new Exception("Forbidden: You exceeded your overdraft limit!");
            }

            Balance -= amount;
        }
        public override string ToString()
        {   
            return base.ToString() + $"Over Draft Limit : {OverDraftLimit}\n\n";
        }
    }


}
