using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace Infrastructure.Data;

internal class BankingAppContextFactory : IDesignTimeDbContextFactory<BankingAppDbContext>
{
    public BankingAppDbContext CreateDbContext(string[] args)
    {
        var optionsBuilder = new DbContextOptionsBuilder<BankingAppDbContext>();

        optionsBuilder.UseNpgsql("Host=localhost;Port=5432;Database=banking_app_db;Username=postgres;Password=postgres");

        return new BankingAppDbContext(optionsBuilder.Options);
    }
}
