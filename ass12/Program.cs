namespace BankTransferApp
{
    public class Program
    {
        public static void Main(string[] args)
        {
            BankAccount account1 = new BankAccount() { AccountNumber = "8166941746", Balance = 100000 };
            BankAccount account2 = new BankAccount() { AccountNumber = "8125068135", Balance = 500500 };

            account1.Transfer(account2, 2000);
            Console.WriteLine($"Account {account1.AccountNumber} Balance: {account1.Balance}");
            Console.WriteLine($"Account {account2.AccountNumber} Balance: {account2.Balance}");
        }
    }

    public class BankAccount
    {
        public string AccountNumber { get; set; }
        public double Balance { get; set; }

        public void Transfer(BankAccount target, double amount)
        {
            if (amount <= Balance)
            {
                Balance -= amount;
                target.Balance += amount;
                Console.WriteLine($"Transferred {amount} from account {AccountNumber} to account {target.AccountNumber}.");
            }
            else
            {
                Console.WriteLine($"Insufficient funds in account {AccountNumber}. Transfer failed.");
            }
        }
    }
}