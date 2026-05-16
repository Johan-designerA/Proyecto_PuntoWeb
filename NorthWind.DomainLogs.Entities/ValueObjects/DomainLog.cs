using System.Runtime.CompilerServices;

namespace NorthWind.DomainLogs.Entities.ValueObjects;

public class DomainLog(
    string information,
    string userName,
    string? accion = null,
    string? error = null,
    [CallerMemberName] string metodo = "",
    [CallerFilePath] string rutaArchivo = "",
    [CallerLineNumber] int linea = 0)
{
    public DateTime DateTime { get; } = DateTime.Now;
    public string Information => information;
    public string UserName => userName;
    public string? Accion => accion;
    public string? Error => error;
    public string Lugar => rutaArchivo; // Ahora Lugar devuelve la ruta completa del archivo
    public string Clase => System.IO.Path.GetFileNameWithoutExtension(rutaArchivo); // Clase extrae solo el nombre del archivo de la ruta
    public string Metodo => metodo; // Creamos esta propiedad para que el Repositorio la asigne a "Evento"
    public int Linea => linea;
}
