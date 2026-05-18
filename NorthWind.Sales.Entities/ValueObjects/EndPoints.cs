namespace NorthWind.Sales.Entities.ValueObjects;

public class EndPoints
{
    public const string CreateOrder = $"/{nameof(CreateOrder)}";
    public const string Customers = "/customers";
    public const string Products = "/products";
    public const string Locations = "/locations";
    public const string Sales = "/sales";
    public const string Users = "/users";
    public const string CreateOrderPostgres = $"/{nameof(CreateOrderPostgres)}";
    public const string Logs = "/logs";

}
