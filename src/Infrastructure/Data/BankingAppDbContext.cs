using Infrastructure.Entity;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace Infrastructure.Data;

public class BankingAppDbContext : DbContext
{
    public DbSet<Account> Accounts { get; set; } = default!;
    public DbSet<Customer> Customers { get; set; } = default!;
    public DbSet<Transaction> Transactions { get; set; } = default!;

    public BankingAppDbContext() { }
    public BankingAppDbContext(DbContextOptions<BankingAppDbContext> options) : base(options)
    {
    }
}
