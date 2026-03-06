using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using MigrationService;

var builder = Host.CreateApplicationBuilder(args);

builder.AddServiceDefaults();
builder.Services.AddHostedService<Worker>();

builder.AddNpgsqlDbContext<BankingAppDbContext>("banking-app-db", configureDbContextOptions: optionBuilder =>
{
    optionBuilder.UseNpgsql(builder => builder.MigrationsAssembly(typeof(BankingAppDbContext).Assembly.FullName));
}
);

var host = builder.Build();
host.Run();
