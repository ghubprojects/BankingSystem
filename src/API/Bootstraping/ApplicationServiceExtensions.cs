using Asp.Versioning;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace API.Bootstraping;

public static class ApplicationServiceExtensions
{
    public static IHostApplicationBuilder AddApplicationServices(this IHostApplicationBuilder builder)
    {
        builder.AddServiceDefaults();
        builder.Services.AddOpenApi();

        builder.Services.AddApiVersioning(
            opts => {
                opts.ReportApiVersions = true;
                opts.ApiVersionReader = ApiVersionReader.Combine(
                    new UrlSegmentApiVersionReader(),
                    new HeaderApiVersionReader("X-Version")
                    );
            }
        );

        builder.AddNpgsqlDbContext<BankingAppDbContext>("banking-app-db", configureDbContextOptions: dbContextOptionsBuilder =>
        {
            dbContextOptionsBuilder.UseNpgsql(builder => builder.MigrationsAssembly(typeof(BankingAppDbContext).Assembly.FullName));
        });

        return builder;
    }
}