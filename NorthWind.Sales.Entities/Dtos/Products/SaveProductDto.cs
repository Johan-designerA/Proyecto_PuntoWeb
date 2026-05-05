namespace NorthWind.Sales.Entities.Dtos.Products;

public class SaveProductDto
{
    public string Name { get; set; } = string.Empty;
    public short UnitsInStock { get; set; }
    public decimal UnitPrice { get; set; }
    public bool Estado { get; set; }
    public decimal Iva { get; set; }
    public byte[]? Imagen { get; set; }
}
