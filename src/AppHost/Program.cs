using Projects;

var builder = DistributedApplication.CreateBuilder(args);

var postgres = builder.AddPostgres("postgres")
    .WithImageTag("latest")
    .WithVolume("banking-app-db", "/var/lib/postgresql")
    .WithLifetime(ContainerLifetime.Persistent)
    .WithPgWeb();

var bankingAppDb = postgres.AddDatabase("banking-app-db", "banking-app");

var migrationService = builder.AddProject<MigrationService>("migrationservice")
    .WithReference(bankingAppDb)
    .WaitFor(bankingAppDb);

builder.AddProject<API>("banking-app-api")
    .WithReference(bankingAppDb)
    .WaitFor(postgres)
    .WaitForCompletion(migrationService);

builder.Build().Run();
