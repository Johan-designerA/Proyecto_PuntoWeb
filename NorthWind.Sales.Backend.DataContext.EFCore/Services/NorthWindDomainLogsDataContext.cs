
namespace NorthWind.Sales.Backend.DataContext.EFCore.Services;

internal class NorthWindDomainLogsDataContext(IOptions<DBOptions> dbOptions) :
NorthWindDomainLogsContext(dbOptions),
INorthWindDomainLogsDataContext
{
    IQueryable<DomainLog> INorthWindDomainLogsDataContext.DomainLogs => DomainLogs;



    public async Task AddLogAsync(DomainLog log) =>
    await AddAsync(log);
    public async Task SaveChangesAsync() =>
        await GuardDBContext.AgainstSaveChangesErrorAsync(this);



    public async Task<int> CountAsync<ReturnType>(IQueryable<ReturnType> queryable) =>
        await queryable.CountAsync();

    public async Task<ReturnType?> SingleOrDefaultAsync<ReturnType>(IQueryable<ReturnType> queryable) =>
        await queryable.SingleOrDefaultAsync();

    public async Task<IEnumerable<ReturnType>> ToListAsync<ReturnType>(IQueryable<ReturnType> queryable) =>
        await queryable.ToListAsync();
}
