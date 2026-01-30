
namespace NorthWind.UserServices;
public static class DependencyContainer
{
    public static IServiceCollection AddUserServices(
    this IServiceCollection services)
    {
        services.AddHttpContextAccessor();
        services.AddSingleton<IUserService, UserServiceFake>();
        return services;
    }
}
