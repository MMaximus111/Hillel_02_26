namespace Lesson15.BankApi.Entities;

public class Transaction
{
    public int Id { get; set; }
    public TransactionKind Kind { get; set; }
    public TransactionSource Source { get; set; }
    public decimal Amount { get; set; }
}