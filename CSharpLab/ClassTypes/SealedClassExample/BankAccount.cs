namespace ClassTypesLab.SealedClassExample
{
    public sealed class BankAccount
    {
        private int _balance;
        public int Balance
        {
            get { return _balance; }
        }

        public BankAccount()
        {
            _balance = 0;
        }
        public BankAccount(int initialBalance)
        {
            _balance = initialBalance;
        }

        public void Withdraw(int amount)
        {
            _balance -= amount;
        }
        public void Deposit(int amount)
        {
            _balance += amount;
        }
    }

    
    //will result in a compile error
    //public class BankAccountSubCalss : BankAccount
    //{

    //}
}
