namespace Lesson15.BankApi.DataTransferObjects;

public class UpdateAccountDto
{
    public required string FirstName { get; init; }
    public required string LastName { get; init; }
    public required DateTime DateOfBirth { get; init; }
}