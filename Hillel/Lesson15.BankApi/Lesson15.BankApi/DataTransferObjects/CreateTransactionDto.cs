using Lesson15.BankApi.Entities;

namespace Lesson15.BankApi.DataTransferObjects;

public record CreateTransactionDto
{
    public TransactionKind Kind { get; init; }
    public TransactionSource Source { get; init; }
    public decimal Amount { get; init; }
    public int RecipientAccountId { get; init; }
}