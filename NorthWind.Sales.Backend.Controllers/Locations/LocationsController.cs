namespace Microsoft.AspNetCore.Builder;

public static class LocationsController
{
    public static WebApplication UseLocationsController(this WebApplication app)
    {
        var group = app.MapGroup(EndPoints.Locations)
            .RequireAuthorization();

        group.MapGet("/countries",
            async (ILocationsService service) =>
                Results.Ok(await service.GetCountriesAsync()));

        group.MapGet("/countries/{countryId:int}/cities",
            async (int countryId, ILocationsService service) =>
                Results.Ok(await service.GetCitiesByCountry(countryId)));

        group.MapGet("/cities/{cityId:int}/postal-codes",
            async (int cityId, ILocationsService service) =>
                Results.Ok(await service.GetPostalCodesByCity(cityId)));

        return app;
    }
}
