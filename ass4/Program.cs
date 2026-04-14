namespace BankApp
{
    public class Program
    {
        public static void Main(string[] args)
        {
            BankAccount account1 = new BankAccount() { AccountNumber = "9109356712", Balance = 700000 };
            BankAccount account2 = new BankAccount() { AccountNumber = "8163984759", Balance = 200000 };

            account1.Deposit(2000);
            account1.Withdraw(1500);
            Console.WriteLine($"Account {account1.AccountNumber} Balance: {account1.Balance}");

            account2.Deposit(300);
            account2.Withdraw(100);
            Console.WriteLine($"Account {account2.AccountNumber} Balance: {account2.Balance}");
        }
    }

    public class BankAccount
    {
        public string AccountNumber { get; set; }
        public double Balance { get; set; }

        public void Deposit(double amount)
        {
            Balance += amount;
            Console.WriteLine($"Deposited {amount} to account {AccountNumber}. New balance: {Balance}");
        }

        public void Withdraw(double amount)
        {
            if (amount <= Balance)
            {
                Balance -= amount;
                Console.WriteLine($"Withdrew {amount} from account {AccountNumber}. New balance: {Balance}");
            }
            else
            {
                Console.WriteLine($"Insufficient funds in account {AccountNumber}. Withdrawal failed.");
            }
        }
    }
}
