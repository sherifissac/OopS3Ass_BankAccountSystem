namespace OopS3Ass_BankAccountSystem
{
    internal class Program
    {
        static void Main(string[] args)
        {
            SavingsAccount savingsAccount = new SavingsAccount("Ali", 1000);
            savingsAccount.Deposit(1000);
            savingsAccount.Withdraw(100);
            savingsAccount.ShowAccountDetails();
            Console.WriteLine("\n");
            CurrentAccount currentAccount = new CurrentAccount("Ahmed", 2000);
            currentAccount.Deposit(500);
            currentAccount.Withdraw(300);
            currentAccount.ShowAccountDetails();
        }

        //Define Enum that contains accout types
        public enum AccountType
        {
            Savings,
            Current
        }
        //Define class BankAccount
        public class BankAccount
        {
            //Define Fields
            private int _accountNumber;
            private string _ownerName;
            protected double _balance;
            private DateTime _createdDate;
            private AccountType _accountType;

            //Define Properties
            public int AccountNumber { get { return _accountNumber; } }
            public string OwnerName
            {
                get
                {
                    return _ownerName;
                }
                set
                {
                    if (string.IsNullOrEmpty(value))
                    {
                        throw new ArgumentException("Owner name cannot be empty.");
                    }
                    else
                    {
                        _ownerName = value;
                    }
                }
            }

            public DateTime CreatedDate { get { return _createdDate; } }
            public AccountType AccountType
            {
                get
                {
                    return _accountType;
                }
                set
                {
                    if (value == AccountType.Savings || value == AccountType.Current)
                    {
                        _accountType = value;
                    }
                    else
                    {
                        throw new ArgumentException("Invalid account type.");
                    }
                }
            }

            //Define Constructor
            public BankAccount(string ownerName, double initialBalance)
            {
                Random rand = new Random();
                _accountNumber = rand.Next(100000, 999999);
                _ownerName = ownerName;
                _balance = initialBalance;
                _createdDate = DateTime.Now;
            }

            //Define Methods
            //Basic Deposit method
            public virtual void Deposit(double amount)
            {
                if (amount <= 0)
                {
                    throw new ArgumentException("Deposit amount cannot be zero or negative.");
                }
                else
                {
                    _balance += amount;
                    Console.WriteLine($"Deposit {amount} successful. New balance: {_balance}");
                }
            }

            //Basic Withdraw method
            public virtual void Withdraw(double amount)
            {
                if (amount <= 0)
                {
                    throw new ArgumentException("Withdraw amount cannot be zero or negative.");
                }
                else if (amount > _balance)
                {
                    throw new InvalidOperationException("Insufficient funds.");
                }
                else
                {
                    _balance -= amount;
                    Console.WriteLine($"Withdraw {amount} successful. New balance: {_balance}");
                }
            }

            public void ShowAccountDetails()
            {
                Console.WriteLine("==Account Details==");
                Console.WriteLine($"Account Number: {_accountNumber}");
                Console.WriteLine($"Owner Name: {_ownerName}");
                Console.WriteLine($"Balance: {_balance}");
                Console.WriteLine($"Created Date: {_createdDate}");
                Console.WriteLine($"Account Type: {_accountType}");
                Console.WriteLine("==End of Report==");
            }
        }

        //Define saving Account
        public class SavingsAccount : BankAccount
        {
            public SavingsAccount(string ownerName, double initialBalance) : base(ownerName, initialBalance)
            {
                AccountType = AccountType.Savings;
            }
            //adds monthly interst 5% to the balance
            public override void Deposit(double amount)
            {
                double interest = _balance * 0.05;
                _balance += interest;
                Console.WriteLine($"Interest added: {interest}. New balance: {_balance}");
            }
        }

        //Define Current Account
        public class CurrentAccount : BankAccount
        {
            public CurrentAccount(string ownerName, double initialBalance) : base(ownerName, initialBalance)
            {
                AccountType = AccountType.Current;
            }
            //add charges 10 fee per withdrawal
            public override void Withdraw(double amount)
            {
                if (amount <= 0)
                {
                    throw new ArgumentException("Withdraw amount cannot be zero or negative.");
                }

                // Adding withdrawal charges
                amount += 10;

                if (amount > _balance)
                {
                    throw new InvalidOperationException("Insufficient funds..");
                }
                else
                {
                    _balance -= amount;
                    Console.WriteLine($"Withdraw {amount} (including withdraw charges)  successful. New balance: {_balance}");
                }
            }
        }
    }
}
