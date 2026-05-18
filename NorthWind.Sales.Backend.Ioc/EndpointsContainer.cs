using Microsoft.AspNetCore.Builder;
using NorthWind.Sales.Backend.Controllers.Logs;
//using System.Runtime.CompilerServices;

namespace NorthWind.Sales.Backend.Ioc;

// Esta clase permite registrar TODOS los endpoints del proyecto.
public static class EndpointsContainer 
{
    public static WebApplication MapNorthWindSalesEndPoints(this WebApplication app)
    {
        // Registrar el método "GET" del controlador para que sea visible fuera del proyecto
        // y se pueda consumir por una cliente.
        // GET, POST, PUT, DELETE, 
        app.UseCreateOrderController();
        app.UseCustomersController();
        app.UseProductsController();
        app.UseLocationsController();
        app.UseSalesController();
        app.UseUsersController();
        // LOGS
        app.UseLogsController();
        app.UseMembershipEndpoints();
        return app;
    }
}
