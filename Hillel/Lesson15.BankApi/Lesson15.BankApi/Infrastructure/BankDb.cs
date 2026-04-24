using Lesson15.BankApi.Entities;

namespace Lesson15.BankApi.Infrastructure;

public static class BankDb
{
    public static List<Account> Accounts { get; set; } = new List<Account>();
    public static List<Transaction> Transactions { get; set; } = new List<Transaction>();
}