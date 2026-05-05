namespace NorthWind.Sales.Backend.BusinessObjects.Interfaces.Sales;

public interface ISalesService
{
    Task<PagedResultDto<SaleSummaryDto>> GetPagedAsync(PagedRequestDto request);
    Task<SaleDetailDto?> GetByIdAsync(int saleId, PagedRequestDto request);
}
