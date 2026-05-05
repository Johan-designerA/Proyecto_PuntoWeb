
namespace NorthWind.Sales.Backend.Repositories.Entities;

public class DomainLog
{
    public int Id { get; set; }
    public DateTime CreatedDate { get; set; }
    public string Information { get; set; }
    public string UserName { get; set; }
    public string? Lugar { get; set; }
    public string? Clase { get; set; }
    public int Linea { get; set; }
    public DateTime Hora { get; set; }
    public string? Accion { get; set; }
    public string? Error { get; set; }
    public string? Usuario { get; set; }
    public string? Evento { get; set; }
}
