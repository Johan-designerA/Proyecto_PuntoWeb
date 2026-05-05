namespace NorthWind.Sales.Entities.Dtos.Customers;

public class SaveCustomerDto
{
    public string Id { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string LastName { get; set; } // 👈 obligatorio
    public decimal CurrentBalance { get; set; }
    public bool Estado { get; set; }
}
