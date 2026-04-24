namespace Lesson15.BankApi.DataTransferObjects;

public record CreateAccountDto
{
    public required string FirstName { get; init; }
    public required string LastName { get; init; }
    public required DateTime DateOfBirth { get; init; }
}