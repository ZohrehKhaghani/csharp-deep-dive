namespace ClassTypesLab.SealedClassExample
{
    public static class BankAccountExtension
    {
        public static bool IsRich(this BankAccount bankAccount)
        {
            if (bankAccount != null && bankAccount.Balance > 10000) 
                return true;

            return false;
        }
    }
}
