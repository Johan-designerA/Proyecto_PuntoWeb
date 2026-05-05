namespace Microsoft.AspNetCore.Builder;

public static class SalesController
{
    public static WebApplication UseSalesController(this WebApplication app)
    {
        var group = app.MapGroup(EndPoints.Sales)
            .RequireAuthorization();

        group.MapGet(string.Empty,
    async (int pageNumber, int pageSize, string? search, string? field, ISalesService service) =>
        await service.GetPagedAsync(new PagedRequestDto
        {
            PageNumber = pageNumber == 0 ? 1 : pageNumber,
            PageSize = pageSize == 0 ? 10 : pageSize,
            Search = search,
            Field = field // 🔥 ESTE ES EL FIX
        }));

        group.MapGet("/{saleId:int}",
            async (int saleId, int detailPageNumber, int detailPageSize, ISalesService service) =>
            {
                var sale = await service.GetByIdAsync(saleId, new PagedRequestDto
                {
                    PageNumber = detailPageNumber == 0 ? 1 : detailPageNumber,
                    PageSize = detailPageSize == 0 ? 10 : detailPageSize
                });

                return sale is null ? Results.NotFound() : Results.Ok(sale);
            });

        return app;
    }
}
