namespace NorthWind.Sales.Backend.Repositories.Entities;

public class PostalCode
{
    public int Id { get; set; }
    public string Code { get; set; }
    public int CityId { get; set; }
    public City City { get; set; }
}
