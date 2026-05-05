namespace NorthWind.Sales.Entities.Dtos.Locations;

public class PostalCodeDto
{
    public int Id { get; init; }
    public string Code { get; init; } = string.Empty;
    public int CityId { get; init; }
}
