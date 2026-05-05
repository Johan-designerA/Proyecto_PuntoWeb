namespace NorthWind.Sales.Backend.BusinessObjects.Interfaces.Locations;

public interface ILocationsService
{
    Task<IEnumerable<CountryDto>> GetCountriesAsync();
    Task<IEnumerable<CityDto>> GetCitiesByCountry(int countryId);
    Task<IEnumerable<PostalCodeDto>> GetPostalCodesByCity(int cityId);
}
