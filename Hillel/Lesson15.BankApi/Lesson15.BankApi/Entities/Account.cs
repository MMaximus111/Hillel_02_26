namespace Lesson15.BankApi.Entities;

public class Account
{
    public Account(Int32 id, String firstName, String lastName, DateTime dateOfBirth, Boolean blocked)
    {
        Id = id;
        FirstName = firstName;
        LastName = lastName;
        DateOfBirth = dateOfBirth;
        Blocked = blocked;
    }

    public int Id { get; set; }
    public string FirstName { get; set; }
    public string LastName { get; set; }
    public DateTime DateOfBirth { get; set; }
    public bool Blocked { get; set; }
    public decimal Balance => Transactions.Sum(x => x.Kind == TransactionKind.Deposit ? x.Amount : -x.Amount);
    public List<Transaction> Transactions { get; set; } = new List<Transaction>();
}