namespace CurexMind.API.Enums
{
    public enum PaymentMethod
    {
        Cash = 1,
        CreditCard = 2,
        Card = 2,
        DebitCard = 3,
        BankTransfer = 4,
        InsuranceCopay = 5,
        MobileWallet = 6,
        Wallet = 6,
        Other = 7
    }

    public enum ShiftStatus
    {
        Open = 1,
        Closed = 2,
        Reconciled = 3
    }
}
