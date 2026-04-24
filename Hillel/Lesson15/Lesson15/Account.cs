namespace Lesson15;

public class Account
{
    private string _fullName;
    
    public Account(string fullName)
    {
        _fullName = fullName;

        FullName = fullName.Trim();
    }

    public string FullName { get; }
    
    public List<Transaction> Transactions { get; } = new List<Transaction>();

    public void Deposit(decimal amount)
    {
        Transaction newTransaction = new Transaction(amount, TransactionKind.Deposit);

        Transactions.Add(newTransaction);
    }

    public void Withdraw(decimal amount)
    {
        Transaction newTransaction = new Transaction(amount, TransactionKind.Withdrawal);
        
        Transactions.Add(newTransaction);
    }
    
    public decimal GetBalance()
    {
        return Transactions.Sum(t => t.Kind == TransactionKind.Deposit ? t.Amount : -t.Amount);
    }
}