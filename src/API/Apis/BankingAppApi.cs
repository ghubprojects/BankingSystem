namespace API.Apis;

public static class BankingAppApi
{
    public static IEndpointRouteBuilder MapBankingAppApi(this IEndpointRouteBuilder app)
    {
        var vApi = app.NewVersionedApi("BankingApp");

        var v1 = vApi
            .MapGroup("api/v{version:apiVersion}/banking-app")
            .HasApiVersion(1, 0);

        v1.MapCustomerEndpoints();
        v1.MapAccountEndpoints();

        return app;
    }
}