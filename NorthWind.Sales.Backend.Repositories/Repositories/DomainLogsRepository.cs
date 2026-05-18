using NorthWind.Sales.Entities.Dtos.Logs;

namespace NorthWind.Sales.Backend.Repositories.Repositories;

internal class DomainLogsRepository(
INorthWindDomainLogsDataContext context) : IDomainLogsRepository, ILogsRepository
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


    //LOGS
    public async Task<PagedResultDto<LogDto>> GetLogs(PagedRequestDto request)
    {

        IQueryable<DomainLog> query = context.DomainLogs;

        if (!string.IsNullOrWhiteSpace(request.Search))
        {
            var searchRaw = request.Search.Trim();
            var field = request.Field?.Trim().ToLower();

            switch (field)
            {
                case "id":
                    query = query.Where(l =>
                        l.Id.ToString().Equals(searchRaw));
                    break;

                case "user":
                    query = query.Where(l =>
                        EF.Functions.Like(l.Usuario, $"{searchRaw}%"));
                    break;

                case "accion":
                    query = query.Where(l =>
                        l.Accion != null && EF.Functions.Like(l.Accion, $"{searchRaw}%"));
                    break;

                case "clase":
                    query = query.Where(l =>
                        l.Clase != null && EF.Functions.Like(l.Clase, $"{searchRaw}%"));
                    break;

                case "evento":
                    query = query.Where(l =>
                        l.Evento != null && EF.Functions.Like(l.Evento, $"{searchRaw}%"));
                    break;

                case "error":
                    query = query.Where(l =>
                        l.Error != null && EF.Functions.Like(l.Error, $"{searchRaw}%"));
                    break;

                default:
                    break;
            }
        }

        int totalCount = await context.CountAsync(query);

        var items = await context.ToListAsync(
            query
                .OrderBy(l => l.Id)
                .Skip((request.PageNumber - 1) * request.PageSize)
                .Take(request.PageSize)
                .Select(l => new LogDto
                {
                    Id = l.Id,
                    CreatedDate = l.CreatedDate,
                    Information = l.Information,
                    UserName = l.UserName,
                    Usuario = l.Usuario,
                    Lugar = l.Lugar,
                    Clase = l.Clase,
                    Linea = l.Linea,
                    Hora = l.Hora,
                    Accion = l.Accion,
                    Error = l.Error,
                    Evento = l.Evento
                })
        );

        return CreatePagedResult(items.ToList(), request, totalCount);
    }

    public async Task SaveChanges() =>
    await context.SaveChangesAsync();

    private static PagedResultDto<T> CreatePagedResult<T>(
        IReadOnlyCollection<T> items,
        PagedRequestDto request,
        int totalCount) =>
        new()
        {
            Items = items,
            PageNumber = request.PageNumber,
            PageSize = request.PageSize,
            TotalCount = totalCount,
            TotalPages = totalCount == 0
                ? 0
                : (int)Math.Ceiling(totalCount / (double)request.PageSize)
        };
}
