using NorthWind.Sales.Backend.UseCases.Common;

namespace NorthWind.Sales.Backend.UseCases.Sales;

internal class SalesService(
    IQueriesRepository queriesRepository,
    IUserService userService) : ISalesService
{
    public async Task<PagedResultDto<SaleSummaryDto>> GetPagedAsync(PagedRequestDto request)
    {
        GuardUser.AgainstUnauthenticated(userService);
        PagingValidationHelper.Validate(request);
        return await queriesRepository.GetSales(NormalizeRequest(request));
    }

    public async Task<SaleDetailDto?> GetByIdAsync(int saleId, PagedRequestDto request)
    {
        GuardUser.AgainstUnauthenticated(userService);
        PagingValidationHelper.Validate(request);
        return await queriesRepository.GetSale(saleId, NormalizeRequest(request));
    }

    private static PagedRequestDto NormalizeRequest(PagedRequestDto request) =>
     new()
     {
         PageNumber = request.PageNumber,
         PageSize = request.PageSize,
         Search = request.Search?.Trim(),
         Field = request.Field?.Trim()
     };
}
