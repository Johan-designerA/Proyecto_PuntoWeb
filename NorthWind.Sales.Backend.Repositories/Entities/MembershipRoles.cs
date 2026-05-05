namespace NorthWind.Sales.Backend.Repositories.Entities;

internal static class MembershipRoles
{
    public const string Employee = "Empleado";
    public const string Administrator = "Administrador";
    public const string Cliente = "Cliente";

    public static string Normalize(string? role) =>
        string.Equals(role, Administrator, StringComparison.OrdinalIgnoreCase) ||
        string.Equals(role, "Administrator", StringComparison.OrdinalIgnoreCase)
            ? Administrator
            : string.Equals(role, Cliente, StringComparison.OrdinalIgnoreCase)
                ? Cliente
                : Employee;

    public static bool IsAdministrator(string? role) =>
        string.Equals(Normalize(role), Administrator, StringComparison.OrdinalIgnoreCase);
}
