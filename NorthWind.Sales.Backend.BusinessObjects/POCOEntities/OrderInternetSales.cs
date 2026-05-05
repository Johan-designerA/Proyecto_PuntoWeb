namespace NorthWind.Sales.Backend.BusinessObjects.POCOEntities;

public class OrderInternetSales
{
    public int Id { get; set; }
    public string CustomerId { get; set; }
    public string ShipAddress { get; set; }
    public string ShipCity { get; set; }
    public string ShipCountry { get; set; }
    public string ShipPostalCode { get; set; }
    public DateTime OrderDate { get; set; } = DateTime.Now;
}
