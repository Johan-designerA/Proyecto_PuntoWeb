namespace NorthWind.Sales.Entities.Dtos.Locations;

public class CityDto
{
    public int Id { get; init; }
    public string Name { get; init; } = string.Empty;
    public int CountryId { get; init; }
}
