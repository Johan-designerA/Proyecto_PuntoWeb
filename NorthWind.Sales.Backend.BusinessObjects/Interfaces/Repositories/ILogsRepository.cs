namespace NorthWind.Sales.Backend.BusinessObjects.Interfaces.Repositories;

public interface ILogsRepository
{
    Task<PagedResultDto<LogDto>> GetLogs(PagedRequestDto request);
}
