namespace NorthWind.Sales.Backend.Repositories.Entities;

public class Country
{
    public int Id { get; set; }
    public string Name { get; set; }
    public ICollection<City> Cities { get; set; } = [];
}
