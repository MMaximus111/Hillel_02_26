using Lesson15.BankApi.DataTransferObjects;
using Lesson15.BankApi.Entities;
using Lesson15.BankApi.Infrastructure;

WebApplicationBuilder builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

WebApplication app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.MapGet("/accounts/{id}", (int id) =>
{
    Account? account = BankDb.Accounts.FirstOrDefault(x => x.Id == id);

    if (account is null)
    {
        return Results.NotFound();
    }

    return Results.Ok(account);
});

app.MapPost("/accounts", (CreateAccountDto dto) =>
{
    if (BankDb.Accounts.Any(x => x.FirstName == dto.FirstName && x.LastName == dto.LastName && x.DateOfBirth == dto.DateOfBirth))
    {
        return Results.BadRequest("An account with the same first name, last name and date of birth already exists.");
    }

    if (string.IsNullOrWhiteSpace(dto.FirstName) || string.IsNullOrWhiteSpace(dto.LastName))
    {
        return Results.BadRequest("First name and last name cannot be empty.");
    }
    
    Account account = new Account(
        BankDb.Accounts.Count + 1,
        dto.FirstName, dto.LastName,
        dto.DateOfBirth,
        false);
    
    BankDb.Accounts.Add(account);

    return Results.Created($"/accounts/{account.Id}", account);
});

app.MapPut("/accounts/{id}", (int id, UpdateAccountDto dto) =>
{
    Account? currentAccount = BankDb.Accounts.FirstOrDefault(x => x.Id == id);

    if (currentAccount is null)
    {
        return Results.NotFound();
    }
    
    if (BankDb.Accounts.Any(x => x.FirstName == dto.FirstName && x.LastName == dto.LastName && x.DateOfBirth == dto.DateOfBirth))
    {
        return Results.BadRequest("An account with the same first name, last name and date of birth already exists.");
    }

    if (string.IsNullOrWhiteSpace(dto.FirstName) || string.IsNullOrWhiteSpace(dto.LastName))
    {
        return Results.BadRequest("First name and last name cannot be empty.");
    }
    
    currentAccount.FirstName = dto.FirstName;
    currentAccount.LastName = dto.LastName;
    currentAccount.DateOfBirth = dto.DateOfBirth;
    
    return Results.Ok(currentAccount);
});

app.MapPost("/transactions", (CreateTransactionDto dto) =>
{
    if (dto.Amount <= 0)
    {
        return Results.BadRequest("Amount must be greater than zero.");
    }
    
    Account? recipientAccount = BankDb.Accounts.FirstOrDefault(x => x.Id == dto.RecipientAccountId);

    if (recipientAccount is null)
    {
        return Results.NotFound();
    }

    Transaction transaction = new Transaction
    {
        Id = BankDb.Transactions.Count + 1,
        Kind = dto.Kind,
        Source = dto.Source,
        Amount = dto.Amount
    };
    
    recipientAccount.Transactions.Add(transaction);
    BankDb.Transactions.Add(transaction);
    
    return Results.Created($"/transactions/{transaction.Id}", transaction);
});

app.Run();
