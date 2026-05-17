namespace NorthWind.Sales.Entities.Dtos.Sales;

public class SaleDetailLineDto
{
    public int ProductId { get; init; }
    public string ProductName { get; init; } = string.Empty;
    public decimal UnitPrice { get; init; }
    public short Quantity { get; init; }
    public decimal LineTotal { get; init; }
    public decimal Iva { get; init; }
}
