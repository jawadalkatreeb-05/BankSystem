using System.ComponentModel;
using System.Diagnostics.Metrics;
using System.Net.NetworkInformation;
using System.Runtime.CompilerServices;
using System.Xml;

namespace BankSystem
{
    internal class Program
    {
        static void Main(string[] args)
        {
            bool isRunning = true;
            Bank myBank = new Bank();

            while (isRunning)
            {
                Console.WriteLine("--- Bank Management System ---");
                Console.WriteLine("1 : Add Account");
                Console.WriteLine("2 : Search an Account");
                Console.WriteLine("3 : Deposit / Withdraw");
                Console.WriteLine("4 : Show All Acounts");
                Console.WriteLine("5 : Exit");
                Console.Write("Select a choice: ");

                string input = Console.ReadLine();

                switch (input)
                {
                    case "1":
                        Console.WriteLine("--- Adding new account ---");
                        int nId;
                        Console.Write("Enter National ID: ");
                        while (!int.TryParse(Console.ReadLine(),out nId))
                        {
                            Console.ForegroundColor = ConsoleColor.Red;
                            Console.WriteLine("[!] Invalid ID, Please enter numbers only: \n");
                            Console.ResetColor();
                            Console.Write("Enter National ID: ");
                        }

                        string fn;
                        do
                        {
                            Console.Write("Enter Your First Name: ");
                            fn = Console.ReadLine();

                            if (string.IsNullOrEmpty(fn) || fn.Any(char.IsDigit))
                            {
                                Console.ForegroundColor = ConsoleColor.Red;
                                Console.WriteLine("Error: Name must be letters only and not empty! \n");
                                Console.ResetColor();
                                
                            }

                        } while (string.IsNullOrWhiteSpace(fn) || fn.Any(char.IsDigit));
                        

                        string ln;
                        Console.Write("Enter Your Last Name: ");
                        while (string.IsNullOrEmpty(ln = Console.ReadLine()) || ln.Any(char.IsDigit))
                        {
                            Console.ForegroundColor = ConsoleColor.Red;
                            Console.WriteLine("Error: Name must be letters only and not empty! \n");
                            Console.ResetColor();
                            Console.Write("Enter Your Last Name: ");
                        }

                        int ph;
                        Console.Write("Enter Phone Number: ");
                        while (!int.TryParse(Console.ReadLine(), out ph))
                        {
                            Console.ForegroundColor = ConsoleColor.Red;
                            Console.WriteLine("[!] Invalid Phone Number, Please use numbers only. \n");
                            Console.ResetColor();
                            Console.Write("Enter Phone Number: ");
                        }
                        Customer newCust = new Customer(nId, fn, ln, ph);

                        Console.WriteLine("\nChoose Account Type: ");
                        Console.WriteLine("1. Current Account (For daily transactions, includes Overdraft Limit).");
                        Console.WriteLine("2. Saving Account (For long-term saving, includes Interest Rate).");
                        int type;
                        Console.Write("Enter Choise: (1 for Current, 2 for Saving) ");
                        while (!int.TryParse(Console.ReadLine(), out type) || type != 1 && type != 2)
                        {
                            Console.ForegroundColor = ConsoleColor.Red;
                            Console.WriteLine("Error: choose ONLY 1 or 2.");
                            Console.ResetColor();
                            Console.Write("Enter Choise: ");
                        }

                        int AccId = new Random().Next(1000, 99999);
                        decimal bal;
                        Console.Write("Enter Initial Balance: ");
                        while (!decimal.TryParse(Console.ReadLine(), out bal) || bal == 0)
                        {
                            Console.ForegroundColor = ConsoleColor.Red;
                            Console.WriteLine("Invalid Balance! Please enter a number.\n");
                            Console.ResetColor();
                            Console.Write("Enter Initial Balance: ");
                        }
                        if (type == 1)
                        {
                            decimal ODLimit;

                            Console.Write("Enter Overdraft Limit (Max amount to borrow): ");
                            while (!decimal.TryParse(Console.ReadLine(), out ODLimit))
                            {
                                Console.ForegroundColor = ConsoleColor.Red;
                                Console.WriteLine("Invalid !, Enter a number. \n");
                                Console.ResetColor();
                                Console.Write("Enter OverDraft Limit: ");
                            }
                            CurrentAccount Cu_account = new CurrentAccount(AccId, newCust, bal, ODLimit);
                            myBank.AddAccount(Cu_account);
                        }
                        else if (type == 2)
                        {
                            decimal interRate;
                            Console.Write("Enter Interest Rate (e.g., 0.05 for 5%): ");
                            while (!decimal.TryParse(Console.ReadLine(), out interRate))
                            {
                                Console.ForegroundColor = ConsoleColor.Red;
                                Console.WriteLine("Invalid Interest Rate! , Please enter a number. \n");
                                Console.ResetColor();
                                Console.Write("Enter Interest Rate: ");                               
                            }

                            SavingAccount Sa_account = new SavingAccount(AccId, newCust, bal, interRate);
                            myBank.AddAccount(Sa_account);

                        }

                        break;

                    case "2":
                        int SearchingId;
                        Console.Write("Enter Account's ID: ");
                        while (!int.TryParse(Console.ReadLine(), out SearchingId))
                        {
                            Console.ForegroundColor = ConsoleColor.Red;
                            Console.WriteLine("\nInvalid ID! ,Please enter a correct ID. \n");
                            Console.ResetColor();
                            Console.Write("Enter Account's ID: ");
                        }
                        Console.WriteLine("Searching ...\n");
                        Thread.Sleep(500);
                        var SearchAcc = myBank.FindAccount(SearchingId);
                        if (SearchAcc == null)
                        {
                            Console.ForegroundColor = ConsoleColor.Red;
                            Console.WriteLine($"\n[!] No Account found with ID: {SearchingId}\n\n");
                            Console.ResetColor();
                        }
                        else
                        {   
                            Console.ForegroundColor = ConsoleColor.Green;
                            Console.WriteLine(SearchAcc);
                            Console.ResetColor();
                        }


                        break;
                    case "3":
                        Account OperAcc = null;
                        int OperId;
                        Console.Write("Enter Your Account ID: ");

                        while (!int.TryParse(Console.ReadLine(),out OperId))
                        {
                            Console.ForegroundColor = ConsoleColor.Red;
                            Console.WriteLine("Invalid ID!, Enter numbers only. \n");
                            Console.ResetColor();
                            Console.Write("Enter Your Account ID: ");
                        }
                        OperAcc = myBank.FindAccount(OperId);

                        if (OperAcc == null)
                        {
                            Console.ForegroundColor = ConsoleColor.Red;
                            Console.WriteLine($"\n[!] Error: Account with ID {OperId} not found. \n");
                            Console.ResetColor();
                        }
                        else
                        {
                            bool exitOpe = false;
                            while (!exitOpe)
                            {
                                Console.ForegroundColor = ConsoleColor.Green;
                                Console.WriteLine($"\nAccount: {OperAcc.Owner.FullName()}| Type: {OperAcc.GetType().Name}");
                                Console.WriteLine($"| Current Balance: {OperAcc.Balance}");

                                // 
                                if (OperAcc is CurrentAccount ca)
                                {
                                    Console.WriteLine($"| Overdraft Limit: {ca.OverDraftLimit}");
                                    Console.WriteLine($"| Total Available: {OperAcc.Balance + ca.OverDraftLimit}");
                                }
                                Console.ResetColor();

                                Console.WriteLine("-------------------------------");
                                Console.WriteLine("1. Deposit \n2. WithDraw \n3. Back to Main Manu \n");
                                Console.Write("Select a choice: ");
                                string op = Console.ReadLine();

                                switch (op)
                                {
                                    case "1":
                                        decimal depAmount = 0;
                                        Console.Write("Enter Amount: ");
                                        while (!decimal.TryParse(Console.ReadLine(), out depAmount) || depAmount <= 0)
                                        {
                                            Console.ForegroundColor = ConsoleColor.Red;
                                            Console.WriteLine("[!] Invalid! Please enter a positive number.\n");
                                            Console.ResetColor();
                                            Console.Write("Enter Amount: ");
                                        }
                                        OperAcc.Deposit(depAmount);
                                        Console.ForegroundColor= ConsoleColor.Green;
                                        Console.WriteLine($"\n[SUCCESS] Added: {depAmount}");
                                        Console.WriteLine($"Current Balance: {OperAcc.Balance}\n");
                                        Console.ResetColor();
                                        break;

                                    case "2":
                                        decimal withAmount;
                                        Console.Write("Enter Amount: ");
                                        while ( !decimal.TryParse(Console.ReadLine(), out withAmount) || withAmount < 0 )
                                        {
                                            Console.ForegroundColor = ConsoleColor.Red;
                                            Console.WriteLine("[!] Invalid Input! Please enter a positive number.");
                                            Console.ResetColor();
                                            Console.Write("Enter Amount: ");
                                        }
                                        try
                                        {
                                            OperAcc.WithDraw(withAmount);
                                            Console.ForegroundColor = ConsoleColor.Green;
                                            Console.WriteLine($"\n[SUCCESS] Withdrawn: {withAmount}");
                                            Console.WriteLine($"Current Balance: {OperAcc.Balance} \n");
                                            Console.ResetColor();
                                        }
                                        catch (Exception ex)
                                        {
                                            Console.ForegroundColor = ConsoleColor.Red;
                                            Console.WriteLine($"\n[BANK ERROR] {ex.Message}\n");
                                            Console.ResetColor();
                                        }
                                        break;
                                    
                               

                                case "3":
                                    exitOpe = true;
                                    break;
                                default:
                                        Console.ForegroundColor = ConsoleColor.Red;
                                        Console.WriteLine("Invalid choice!");
                                        Console.ResetColor();
                                    break;
                                }
                            } }
                
                        break;
                    case "4":
                        myBank.ShowAllAccounts();
                        break;
                    case "5":
                        isRunning = false;
                        Console.WriteLine("Goodbye!");
                        break;
                    default:
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine("Invalid Choice, try again.\n");
                        Console.ResetColor();
                        break;
                }

            }

            Console.ReadKey();
        }
    }

}
