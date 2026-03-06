using API.Models;
using API.Requests;
using API.Services;
using Infrastructure.Entity;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.EntityFrameworkCore;

namespace API.Apis;

public static class AccountsEndpoints
{
    public static IEndpointRouteBuilder MapAccountEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/accounts");

        group.MapGet("/", GetAccounts);
        group.MapGet("/{number}", GetAccountById);
        group.MapPost("/", CreateAccount);
        group.MapPut("/{id:guid}/deposit", Deposit);
        group.MapPut("/{id:guid}/withdraw", Withdraw);
        group.MapPut("/{id:guid}/transfer", Transfer);

        return app;
    }

    // ===== Pagination =====
    private static async Task<Ok<PagedResult<Account>>> GetAccounts(
        [AsParameters] CoreBankingServices services,
        [AsParameters] PagingRequest pagination,
        Guid? customerId)
    {
        var query = services.DbContext.Accounts.AsQueryable();

        if (customerId.HasValue)
            query = query.Where(x => x.CustomerId == customerId);

        return TypedResults.Ok(new PagedResult<Account>(
            pagination.PageIndex,
            pagination.PageSize,
            await query.CountAsync(),
            await query
                .OrderBy(x => x.Number)
                .Skip((pagination.PageIndex - 1) * pagination.PageSize)
                .Take(pagination.PageSize)
                .ToListAsync()
        ));
    }

    private static async Task<Results<Ok<Account>, NotFound>> GetAccountById(
        [AsParameters] CoreBankingServices services,
        string number)
    {
        var account = await services.DbContext.Accounts
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Number == number);

        return account is null
            ? TypedResults.NotFound()
            : TypedResults.Ok(account);
    }

    public static async Task<Results<Ok<Account>, BadRequest>> CreateAccount(
    [AsParameters] CoreBankingServices services,
    CreateAccountRequest request)
    {
        if (request.CustomerId == Guid.Empty)
            return TypedResults.BadRequest();

        if (request.InitialBalance < 0)
            return TypedResults.BadRequest();

        var customerExists = await services.DbContext.Customers
            .AnyAsync(x => x.Id == request.CustomerId);

        if (!customerExists)
            return TypedResults.BadRequest();

        var account = new Account
        {
            Id = Guid.CreateVersion7(),
            CustomerId = request.CustomerId,
            Balance = request.InitialBalance,
            Number = GenerateAccountNumber(),
        };

        services.DbContext.Accounts.Add(account);

        if (request.InitialBalance > 0)
        {
            services.DbContext.Transactions.Add(new Transaction
            {
                Id = Guid.CreateVersion7(),
                AccountId = account.Id,
                Amount = request.InitialBalance,
                DateUtc = DateTime.UtcNow,
                Type = TransactionTypes.Deposit
            });
        }

        await services.DbContext.SaveChangesAsync();

        return TypedResults.Ok(account);
    }

    private static string GenerateAccountNumber()
    {
        return DateTime.UtcNow.Ticks.ToString();
    }

    public static async Task<Results<Ok<Account>, BadRequest, NotFound>> Deposit(
    [AsParameters] CoreBankingServices services,
    Guid id,
    DepositionRequest request)
    {
        if (id == Guid.Empty || request.Amount <= 0)
            return TypedResults.BadRequest();

        var account = await services.DbContext.Accounts
            .FirstOrDefaultAsync(x => x.Id == id);

        if (account is null)
            return TypedResults.NotFound();

        account.Balance += request.Amount;

        services.DbContext.Transactions.Add(new Transaction
        {
            Id = Guid.CreateVersion7(),
            AccountId = account.Id,
            Amount = request.Amount,
            DateUtc = DateTime.UtcNow,
            Type = TransactionTypes.Deposit
        });

        await services.DbContext.SaveChangesAsync();

        return TypedResults.Ok(account);
    }

    private static async Task<Results<Ok<Account>, BadRequest, NotFound>> Withdraw(
    [AsParameters] CoreBankingServices services,
    Guid id,
    WithdrawalRequest request)
    {
        if (id == Guid.Empty || request.Amount <= 0)
            return TypedResults.BadRequest();

        var account = await services.DbContext.Accounts
            .FirstOrDefaultAsync(x => x.Id == id);

        if (account is null)
            return TypedResults.NotFound();

        if (account.Balance < request.Amount)
            return TypedResults.BadRequest();

        account.Balance -= request.Amount;

        services.DbContext.Transactions.Add(new Transaction
        {
            Id = Guid.CreateVersion7(),
            AccountId = account.Id,
            Amount = request.Amount,
            DateUtc = DateTime.UtcNow,
            Type = TransactionTypes.Withdraw
        });

        await services.DbContext.SaveChangesAsync();

        return TypedResults.Ok(account);
    }

    private static async Task<Results<Ok, BadRequest, NotFound>> Transfer(
    [AsParameters] CoreBankingServices services,
    Guid id,
    TransferRequest request)
    {
        if (id == Guid.Empty ||
            string.IsNullOrWhiteSpace(request.DestinationAccountNumber) ||
            request.Amount <= 0)
            return TypedResults.BadRequest();

        var source = await services.DbContext.Accounts
            .FirstOrDefaultAsync(x => x.Id == id);

        if (source is null)
            return TypedResults.NotFound();

        if (source.Balance < request.Amount)
            return TypedResults.BadRequest();

        var destination = await services.DbContext.Accounts
            .FirstOrDefaultAsync(x => x.Number == request.DestinationAccountNumber);

        if (destination is null)
            return TypedResults.NotFound();

        source.Balance -= request.Amount;
        destination.Balance += request.Amount;

        var now = DateTime.UtcNow;

        services.DbContext.Transactions.AddRange(
            new Transaction
            {
                Id = Guid.CreateVersion7(),
                AccountId = source.Id,
                Amount = request.Amount,
                DateUtc = now,
                Type = TransactionTypes.Withdraw
            },
            new Transaction
            {
                Id = Guid.CreateVersion7(),
                AccountId = destination.Id,
                Amount = request.Amount,
                DateUtc = now,
                Type = TransactionTypes.Deposit
            });

        await services.DbContext.SaveChangesAsync();

        return TypedResults.Ok();
    }
}