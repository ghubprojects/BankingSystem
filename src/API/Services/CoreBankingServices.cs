using Infrastructure.Data;

namespace API.Services;

public class CoreBankingServices(BankingAppDbContext dbContext, ILogger<CoreBankingServices> logger)
{
    public BankingAppDbContext DbContext { get; } = dbContext;
    public ILogger<CoreBankingServices> Logger => logger;
}