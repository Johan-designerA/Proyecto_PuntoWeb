
namespace Microsoft.Extensions.DependencyInjection;

public static class DependencyContainer
{
    public static IServiceCollection AddNorthWindSalesServices(
    this IServiceCollection services,
    Action<HttpClient> configureHttpClient, Action<HttpClient> configureMembershipHttpClient)
    {
        services.AddWebApiGateWays(configureHttpClient)
        .AddViewsServices()
        .AddValidationService()
        .AddValidators()
        .AddMembershipServices(configureMembershipHttpClient);
        return services;
    }
}