namespace BankSystem
{
    public class Bank
    {
        private List<Account> accounts = new List<Account>();
        public void AddAccount(Account newAccount)
        {
            accounts.Add(newAccount);
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine($"\nAccount added successfully With ID: {newAccount.Id}\n");
            Console.ResetColor();
        }

        public void RemoveAccount(Account account)
        {
            accounts.Remove(account);
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine($"Account Removed. ");
            Console.ResetColor();
        }
        public void ShowAllAccounts()
        {
            Console.WriteLine($"\n--- Bank Accounts Report ---");
            foreach (Account acc in accounts)
            {
                Console.WriteLine($"ID: {acc.Id} \t| Owner: {acc.Owner.FullName()} \t| Balance: {acc.Balance}");
            }
            Console.WriteLine();
        }
        public Account FindAccount(int Id)
        {
            foreach (Account account in accounts)
            {
                if(Id == account.Id)
                {
                    return account;
                }
            }
            return null;
        }
        // for sorting ...
        // var sortedAccounts = accounts.OrderBy(a => a.Owner.FirstName).ToList();
        public void Count()
        {
            Console.WriteLine(accounts.Count);
        }
        public void TotalBankBalance()
        {
            decimal Total = 0;
            foreach(Account acc in accounts)
            {
                Total += acc.Balance;
            }
            Console.WriteLine($"Total Bank Balance is: {Total} ");
        }
    }
}
