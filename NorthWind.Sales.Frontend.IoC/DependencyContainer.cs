using NorthWind.Sales.Frontend.WebApiGateways;

namespace Microsoft.Extensions.DependencyInjection;

public static class DependencyContainer
{
    public static IServiceCollection AddNorthWindSalesServices(
    this IServiceCollection services,
    Action<HttpClient> configureHttpClient)
    {
        services.AddWebApiGateWays(configureHttpClient)
        .AddViewsServices();
        return services;
    }
}