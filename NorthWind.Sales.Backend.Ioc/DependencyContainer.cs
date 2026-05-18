
using NorthWind.Sales.Backend.BusinessObjects.Interfaces.Logs;

namespace NorthWind.Sales.Backend.Ioc;

public static class DependencyContainer
{
    public static IServiceCollection AddNorthWindSalesServices(this IServiceCollection services,
        Action<DBOptions> configureDBOptions, Action<SmtpOptions> configureSmtpOptions,
        Action<MembershipDBOptions> configureMembershipDBOptions,
        Action<JwtOptions> configureJwtOptions)
    {
        // Agregar cada uno de los servicios al contenedor global para consolidar los servicios
        // que expone cada uno de los proyectos de la solución Backend.
        // Esto facilita el registro de dependencias en las aplicaciones cliente, por ejemplo
        // en una Web API, app de Consola,app Windows Forms, MVC, MUI.
        services.AddUseCaseServices()
            .AddRepositories()
            .AddDataContexts(configureDBOptions)
            .AddPresenters()
            .AddValidationService()
            .AddValidators()
            .AddValidationExceptionHandler()
            .AddUpdateExceptionHandler()
            .AddUnauthorizedAccessExceptionHandler()
            .AddUnhandledExceptionHandler()
            .AddEventServices()
            .AddMailServices(configureSmtpOptions)
            .AddDomainLogsServices()
            .AddTransactionServices()
            .AddUserServices()
            .AddMembershipCoreServices(configureJwtOptions)
            .AddMembershipIdentityServices(configureMembershipDBOptions);

        return services;
    }
}