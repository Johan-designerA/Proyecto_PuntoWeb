namespace Microsoft.AspNetCore.Builder;

public static class CustomersController
{
    public static WebApplication UseCustomersController(this WebApplication app)
    {
        var group = app.MapGroup(EndPoints.Customers)
            .RequireAuthorization();

        group.MapGet(string.Empty,
            async (int pageNumber, int pageSize, string? search, ICustomersService service) =>
            {
                string? field = null;
                string? value = null;

                if (!string.IsNullOrWhiteSpace(search) && search.Contains(':'))
                {
                    var parts = search.Split(':', 2);

                    field = parts[0]?.Trim().ToLower();
                    value = parts[1]?.Trim();
                }

                return await service.GetPagedAsync(new PagedRequestDto
                {
                    PageNumber = pageNumber == 0 ? 1 : pageNumber,
                    PageSize = pageSize == 0 ? 10 : pageSize,
                    Search = value,
                    Field = field
                });
            });

        group.MapGet("/{customerId}",
            async (string customerId, ICustomersService service) =>
            {
                var customer = await service.GetByIdAsync(customerId);
                return customer is null ? Results.NotFound() : Results.Ok(customer);
            });

        group.MapPost(string.Empty,
       async (SaveCustomerDto customer, ICustomersService service) =>
           Results.Ok(await service.CreateAsync(customer)));

        group.MapPut("/{customerId}",
            async (string customerId, SaveCustomerDto customer, ICustomersService service) =>
                Results.Ok(await service.UpdateAsync(customerId, customer)));

        group.MapDelete("/{customerId}",
            async (string customerId, ICustomersService service) =>
            {
                await service.DeleteAsync(customerId);
                return Results.NoContent();
            });

        return app;
    }
}
