namespace NorthWind.Sales.Backend.Repositories;

public static class DependencyContainer
{
    public static IServiceCollection AddRepositories(this IServiceCollection services)
    {
        services.AddDbContext<MembershipUsersDbContext>();
        services.AddScoped<IMembershipUsersDbContext>(provider =>
            provider.GetRequiredService<MembershipUsersDbContext>());
        services.AddScoped<IPasswordHasher<MembershipUser>, PasswordHasher<MembershipUser>>();
        // Interfaz: ICommandsRepository
        // Clase que implementa la interfaz: CommandsRepository
        services.AddScoped<ICommandsRepository, CommandsRepository>();
        services.AddScoped<IQueriesRepository, QueriesRepository>();
        services.AddScoped<IUsersRepository, UsersRepository>();
        services.AddScoped<IDomainLogsRepository, DomainLogsRepository>();
        //logs
        services.AddScoped<ILogsRepository, DomainLogsRepository>();    
        // Agregar el servicio al contenedor de dependencias
        return services;
    }
}
