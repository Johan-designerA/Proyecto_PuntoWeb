
namespace NorthWind.Sales.Backend.Repositories.Interfaces;

public interface INorthWindDomainLogsDataContext
{
    Task AddLogAsync(Entities.DomainLog log);
    Task SaveChangesAsync();

    //LOGS
    IQueryable<DomainLog> DomainLogs { get; }
    Task<int> CountAsync<ReturnType>(IQueryable<ReturnType> queryable);
    Task<IEnumerable<ReturnType>> ToListAsync<ReturnType>(IQueryable<ReturnType> queryable);
    Task<ReturnType?> SingleOrDefaultAsync<ReturnType>(IQueryable<ReturnType> queryable);
}
