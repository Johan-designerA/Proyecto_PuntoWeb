using NorthWind.Sales.Backend.BusinessObjects.Interfaces.Logs;
using NorthWind.Sales.Backend.UseCases.Common;
using NorthWind.Sales.Entities.Dtos.Logs;

namespace NorthWind.Sales.Backend.UseCases.Logs;

internal class LogsService(
    ILogsRepository logsRepository,
    IUserService userService
    ) : ILogsService
{
    public async Task<PagedResultDto<LogDto>> GetPagedAsync(PagedRequestDto request)
    {
        GuardUser.AgainstUnauthenticated(userService);
        PagingValidationHelper.Validate(request);

        return await logsRepository.GetLogs(NormalizeRequest(request));
    }

    private static PagedRequestDto NormalizeRequest(PagedRequestDto request) =>
        new()
        {
            PageNumber = request.PageNumber,
            PageSize = request.PageSize,
            Search = request.Search?.Trim(),
            Field = request.Field?.Trim().ToLower()
        };
}
