

namespace NorthWind.Sales.Backend.Repositories.Repositories;

internal class DomainLogsRepository(
INorthWindDomainLogsDataContext context) : IDomainLogsRepository
{
    public async Task Add(DomainLogs.Entities.ValueObjects.DomainLog log)
    {
        await context.AddLogAsync(new Entities.DomainLog
        {
            CreatedDate = log.DateTime,
            Information = log.Information,
            UserName = log.UserName,
            Hora = log.DateTime,
            Usuario = log.UserName,
            Evento = log.Information
        });
    }
    public async Task SaveChanges() =>
    await context.SaveChangesAsync();
}
