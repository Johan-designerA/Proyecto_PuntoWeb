namespace NorthWind.Sales.Entities.Dtos.Products;

public class ProductDto
{
    public int Id { get; init; }
    public string Name { get; init; } = string.Empty;
    public short UnitsInStock { get; init; }
    public decimal UnitPrice { get; init; }
}
