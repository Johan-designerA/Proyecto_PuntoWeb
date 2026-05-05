namespace Microsoft.AspNetCore.Builder;

public static class ProductsController
{
    public static WebApplication UseProductsController(this WebApplication app)
    {
        var group = app.MapGroup(EndPoints.Products)
            .RequireAuthorization();

        group.MapGet(string.Empty,
        async (int pageNumber, int pageSize, string? search, IProductsService service) =>
        {
            string? field = null;
            string? value = null;

            if (!string.IsNullOrWhiteSpace(search) && search.Contains(':'))
            {
                var parts = search.Split(':', 2);

                field = parts[0]?.Trim().ToLower();
                value = parts[1]?.Trim();
            }
           

            Console.WriteLine($"FIELD: {field} | VALUE: {value}");

            return await service.GetPagedAsync(new PagedRequestDto
            {
                PageNumber = pageNumber == 0 ? 1 : pageNumber,
                PageSize = pageSize == 0 ? 10 : pageSize,
                Search = value,
                Field = field
            });
        });

        group.MapGet("/{productId:int}",
            async (int productId, IProductsService service) =>
            {
                var product = await service.GetByIdAsync(productId);
                return product is null ? Results.NotFound() : Results.Ok(product);
            });

        group.MapPost(string.Empty,
            async (SaveProductDto product, IProductsService service) =>
                Results.Ok(await service.CreateAsync(product)));

        group.MapPut("/{productId:int}",
            async (int productId, SaveProductDto product, IProductsService service) =>
                Results.Ok(await service.UpdateAsync(productId, product)));

        group.MapDelete("/{productId:int}",
            async (int productId, IProductsService service) =>
            {
                await service.DeleteAsync(productId);
                return Results.NoContent();
            });

        return app;
    }
}
