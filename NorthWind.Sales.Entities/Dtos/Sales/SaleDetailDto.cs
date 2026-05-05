using NorthWind.Sales.Entities.Dtos.Common;

namespace NorthWind.Sales.Entities.Dtos.Sales;

public class SaleDetailDto
{
    public int Id { get; init; }
    public string CustomerId { get; init; } = string.Empty;
    public string CustomerName { get; init; } = string.Empty;
    public string CustomerLastName { get; init; } = string.Empty;
    public DateTime OrderDate { get; init; }
    public string ShipAddress { get; init; } = string.Empty;
    public string ShipCity { get; init; } = string.Empty;
    public string ShipCountry { get; init; } = string.Empty;
    public string ShipPostalCode { get; init; } = string.Empty;
    public decimal TotalAmount { get; init; }
    public int TotalItems { get; init; }
    public PagedResultDto<SaleDetailLineDto> Details { get; init; } = new();
}
