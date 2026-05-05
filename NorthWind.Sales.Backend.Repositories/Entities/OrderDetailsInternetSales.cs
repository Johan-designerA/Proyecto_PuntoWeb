namespace NorthWind.Sales.Backend.Repositories.Entities;

public class OrderDetailsInternetSales
{
    public int OrderInternetSalesId { get; set; }
    public OrderInternetSales OrderInternetSales { get; set; }
    public int ProductId { get; set; }
    public decimal UnitPrice { get; set; }
    public short Quantity { get; set; }
}
