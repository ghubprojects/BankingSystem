using API.Apis;
using API.Requests;
using API.Services;
using Infrastructure.Data;
using Infrastructure.Entity;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;

namespace UnitTests;

public class BankingAppUnitTests
{
    private SqliteConnection _sqliteConnection = default!;
    private DbContextOptions<BankingAppDbContext> _dbContextOptions = default!;

    [Fact]
    public void Create_Customer_UnitTest()
    {
        // Arrange
        _sqliteConnection = new SqliteConnection("DataSource=:memory:");
        _sqliteConnection.Open();
        _dbContextOptions = new DbContextOptionsBuilder<BankingAppDbContext>()
            .UseSqlite(_sqliteConnection)
            .Options;

        using (var context = new BankingAppDbContext(_dbContextOptions))
        {
            context.Database.EnsureCreated();

            var services = new CoreBankingServices(context, NullLogger<CoreBankingServices>.Instance);

            var customer = new Infrastructure.Entity.Customer()
            {
                Id = Guid.NewGuid(),
                Name = "John Doe",
                Address = "123 Main St",
                Accounts = []
            };

            // Act
            var result = CustomersEndpoints.CreateCustomer(services, customer);

            // Assert
            Assert.NotNull(result);

            // Verify that the customer was added to the database
            var addedCustomer = context.Customers.FirstOrDefault(c => c.Id == customer.Id);
            Assert.NotNull(addedCustomer);
            Assert.Equal(customer.Name, addedCustomer.Name);
            Assert.Equal(customer.Address, addedCustomer.Address);
            Assert.Equal(customer.Accounts.Count, addedCustomer.Accounts.Count);
        }
    }


    [Theory]
    [InlineData(1000)]
    [InlineData(5000)]
    [InlineData(10000)]
    [InlineData(9999999999)]
    [InlineData(9999999999.99999)]
    public async Task Create_Customer_And_Deposit_UnitTest(decimal depositAmount)
    {
        // Arrange
        _sqliteConnection = new SqliteConnection("DataSource=:memory:");
        _sqliteConnection.Open();
        _dbContextOptions = new DbContextOptionsBuilder<BankingAppDbContext>()
            .UseSqlite(_sqliteConnection)
            .Options;

        using var context = new BankingAppDbContext(_dbContextOptions);
        context.Database.EnsureCreated();

        var services = new CoreBankingServices(context, NullLogger<CoreBankingServices>.Instance);

        var customer = new Infrastructure.Entity.Customer()
        {
            Id = Guid.NewGuid(),
            Name = "John Doe",
            Address = "123 Main St",
            Accounts = []
        };

        // Act
        var result = CustomersEndpoints.CreateCustomer(services, customer);

        // Assert
        Assert.NotNull(result);

        // Verify that the customer was added to the database
        var addedCustomer = context.Customers.FirstOrDefault(c => c.Id == customer.Id);
        Assert.NotNull(addedCustomer);

        // Create an account for the customer
        var accountResult = await AccountsEndpoints.CreateAccount(services, new CreateAccountRequest()
        {
            CustomerId = addedCustomer.Id,
            InitialBalance = 0
        });

        // Assert that the account was created successfully
        Assert.NotNull(accountResult);

        // Extract the account from the result
        var account = ((Ok<Account>)accountResult.Result).Value;
        Assert.NotNull(account);

        // Deposit money into the account
        var depositResult = await AccountsEndpoints.Deposit(services, account.Id, new DepositionRequest()
        {
            Amount = depositAmount
        });

        // Assert that the deposit was successful
        Assert.NotNull(depositResult);

        // Verify that the account balance was updated
        var updatedAccount = context.Accounts.FirstOrDefault(a => a.Id == account.Id);
        Assert.NotNull(updatedAccount);
        Assert.Equal(depositAmount, updatedAccount.Balance);

        var transaction = context.Transactions.Where(t => t.AccountId == account.Id);
        Assert.NotNull(transaction);
        Assert.Equal(1, transaction.Count());
        Assert.Equal(depositAmount, transaction.First().Amount);
    }
}
