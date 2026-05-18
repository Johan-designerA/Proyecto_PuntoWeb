using Microsoft.AspNetCore.Builder;
using NorthWind.Sales.Backend.BusinessObjects.Interfaces.Logs;

namespace NorthWind.Sales.Backend.Controllers.Logs;

public static class LogsController
{
    public static WebApplication UseLogsController(this WebApplication app)
    {
        var group = app.MapGroup(EndPoints.Logs)
            .RequireAuthorization();

        group.MapGet(string.Empty,
            async (int pageNumber, int pageSize, string? search, ILogsService service) =>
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

        return app;
    }
}
