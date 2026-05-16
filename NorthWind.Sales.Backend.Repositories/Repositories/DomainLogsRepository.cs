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
            // Datos tecnicos capturados automaticamente con la entidad DomainLog
            Lugar = log.Lugar,
            Clase = log.Clase,
            Linea = log.Linea,
            Hora = log.DateTime,
            Accion = log.Accion,
            Error = log.Error,
            Usuario = log.UserName,
            Evento = log.Metodo
        });
    }
    public async Task SaveChanges() =>
    await context.SaveChangesAsync();
}
