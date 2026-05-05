namespace NorthWind.Sales.Entities.Dtos.Customers;

public class CustomerDto
{
    public string Id { get; init; } = string.Empty;
    public string Name { get; init; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public decimal CurrentBalance { get; init; }
    public bool Estado { get; init; }
}
