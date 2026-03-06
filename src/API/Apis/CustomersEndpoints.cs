using API.Models;
using API.Services;
using Infrastructure.Entity;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.EntityFrameworkCore;

namespace API.Apis;

public static class CustomersEndpoints
{
    public static IEndpointRouteBuilder MapCustomerEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/customers");

        group.MapGet("/", GetCustomers);
        group.MapGet("/{id:guid}", GetCustomerById);
        group.MapPost("/", CreateCustomer);

        return app;
    }

    private static async Task<Ok<PagedResult<Customer>>> GetCustomers(
        [AsParameters] CoreBankingServices services,
        [AsParameters] PagingRequest pagination)
    {
        var query = services.DbContext.Customers.AsNoTracking();

        return TypedResults.Ok(new PagedResult<Customer>(
            pagination.PageIndex,
            pagination.PageSize,
            await query.CountAsync(),
            await query
                .OrderBy(c => c.Name)
                .Skip((pagination.PageIndex - 1) * pagination.PageSize)
                .Take(pagination.PageSize)
                .ToListAsync()
        ));
    }

    private static async Task<Results<Ok<Customer>, NotFound>> GetCustomerById(
        [AsParameters] CoreBankingServices services,
        Guid id)
    {
        var customer = await services.DbContext.Customers
            .AsNoTracking()
            .FirstOrDefaultAsync(c => c.Id == id);

        return customer is null 
            ? TypedResults.NotFound()
            : TypedResults.Ok(customer);
    }

    public static async Task<Results<Ok<Customer>, BadRequest>> CreateCustomer(
        [AsParameters] CoreBankingServices services,
        Customer customer)
    {
        if (string.IsNullOrWhiteSpace(customer.Name))
            return TypedResults.BadRequest();

        customer.Address ??= "";

        if (customer.Id == Guid.Empty)
            customer.Id = Guid.CreateVersion7();


        services.DbContext.Customers.Add(customer);
        await services.DbContext.SaveChangesAsync();

        return TypedResults.Ok(customer);
    }
}