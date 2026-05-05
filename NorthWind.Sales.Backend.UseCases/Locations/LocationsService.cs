namespace NorthWind.Sales.Backend.UseCases.Locations;

internal class LocationsService(
    IQueriesRepository queriesRepository,
    IUserService userService) : ILocationsService
{
    public async Task<IEnumerable<CountryDto>> GetCountriesAsync()
    {
        GuardUser.AgainstUnauthenticated(userService);
        return await queriesRepository.GetCountries();
    }

    public async Task<IEnumerable<CityDto>> GetCitiesByCountry(int countryId)
    {
        GuardUser.AgainstUnauthenticated(userService);
        return await queriesRepository.GetCitiesByCountry(countryId);
    }

    public async Task<IEnumerable<PostalCodeDto>> GetPostalCodesByCity(int cityId)
    {
        GuardUser.AgainstUnauthenticated(userService);
        return await queriesRepository.GetPostalCodesByCity(cityId);
    }
}
