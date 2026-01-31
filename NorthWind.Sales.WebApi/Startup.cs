
namespace NorthWind.Sales.WebApi;
// Clase auxiliar para configurar los servicios del proyecto.
internal static class Startup
{
    public static WebApplication CreateWebApplication(this WebApplicationBuilder builder)
    {
        // Configurar el componente que permite explorar Web API en el navegador usando Swagger 
        builder.Services.AddEndpointsApiExplorer();


        // Agregar el componente que construye los objetos para documentar los endpoints de Swagger
        // con la funcionalidad de ApiExplorer
        // Genera la documentación de Swagger/OpenAPI. Permite probar la API desde el navegador.
        builder.Services.AddSwaggerGenBearer();

        // Registrar los servicios de la aplicación
        builder.Services.AddNorthWindSalesServices(
            dbObtions =>
                builder.Configuration.GetSection(DBOptions.SectionKey)
                .Bind(dbObtions),
            smtpOptions =>
                builder.Configuration.GetSection(SmtpOptions.SectionKey)
                .Bind(smtpOptions),
            membershipDBOptions =>
                builder.Configuration.GetSection(MembershipDBOptions.SectionKey)
                .Bind(membershipDBOptions),
            jwtOptions =>
                builder.Configuration
                .GetSection(JwtOptions.SectionKey)
                .Bind(jwtOptions));
        // Agregar el soport para CORS para que clientes que se ejecutan en el navegador Web
        // (como por ejemplo: React, Vue, Angular, Svelte, Solid, Next, Blazor, etc) puedan
        // utilizar la Web API
        builder.Services.AddCors(options => 
        {
            options.AddDefaultPolicy(config =>
            {
                config.AllowAnyMethod();
                config.AllowAnyHeader();
                config.AllowAnyOrigin();
            });
        });

        builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
            .AddJwtBearer(options =>
            {
                // Establecer la configuración del Token.
                builder.Configuration.GetSection(JwtOptions.SectionKey)
                    .Bind(options.TokenValidationParameters);
                // Establecer la llave para validación de la firma.
                string SecurityKey = builder.Configuration
                     .GetSection(JwtOptions.SectionKey)[nameof(JwtOptions.SecurityKey)];
                byte[] SecurityKeyBytes = Encoding.UTF8.GetBytes(SecurityKey);
               
                options.TokenValidationParameters.IssuerSigningKey =
                    new SymmetricSecurityKey(SecurityKeyBytes);
            });
        builder.Services.AddAuthorization();

        return builder.Build();
    }

    public static WebApplication ConfigureWebApplication(this WebApplication app)
    {
        app.UseExceptionHandler(builder => { });
        // Habilitar el middeware para exponer el documento JSON
        // generado y la interfaz UI de Swagger si se esta en modo de desarrollo

        // Solo si está en modo Desarrollo se habilita Swagger.
        if (app.Environment.IsDevelopment())
        {
            // expone el JSON de la especificación OpenAPI. 
            app.UseSwagger();
            /// proporciona la interfaz visual en / swagger. "Muestra la página de Swagger"
            app.UseSwaggerUI();
        }

        // Registrar los endpoints del proyecto
        app.MapNorthWindSalesEndPoints();

        // Agregar el Middleware CORS
        app.UseCors();
        app.UseAuthentication();
        app.UseAuthorization();

        return app;
    }
}
