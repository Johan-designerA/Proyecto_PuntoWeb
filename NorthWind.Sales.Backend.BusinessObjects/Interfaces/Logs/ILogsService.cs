namespace NorthWind.Sales.Backend.BusinessObjects.Interfaces.Logs;

public interface ILogsService
{
    Task<PagedResultDto<LogDto>> GetPagedAsync(PagedRequestDto request);
}
