namespace NorthWind.Sales.Entities.Dtos.Logs;

public class LogDto
{
    public int Id { get; set; }
    public DateTime CreatedDate { get; set; }
    public string Information { get; set; } = string.Empty;
    public string UserName { get; set; } = string.Empty;
    public string? Lugar { get; set; }
    public string? Clase { get; set; }
    public int Linea { get; set; }
    public DateTime Hora { get; set; }
    public string? Accion { get; set; }
    public string? Error { get; set; }
    public string? Usuario { get; set; }
    public string? Evento { get; set; }
}
