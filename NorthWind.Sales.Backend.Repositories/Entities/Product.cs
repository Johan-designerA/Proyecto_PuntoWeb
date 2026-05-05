
namespace NorthWind.Sales.Backend.Repositories.Entities;

public class Product
{
    public int Id { get; set; }
    public string Name { get; set; }
    public short UnitsInStock { get; set; }
    public decimal UnitPrice { get; set; }
    public bool Estado { get; set; }
    public decimal Iva { get; set; }
    public byte[]? Imagen { get; set; }
}
