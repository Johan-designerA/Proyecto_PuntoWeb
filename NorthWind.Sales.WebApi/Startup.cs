using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.Extensions.FileProviders;
using Microsoft.IdentityModel.Tokens;

namespace NorthWind.Sales.WebApi;

internal static class Startup
{
    public static WebApplication CreateWebApplication(this WebApplicationBuilder builder)
    {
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
                var jwtSection = builder.Configuration.GetSection(JwtOptions.SectionKey);

                string securityKey = jwtSection[nameof(JwtOptions.SecurityKey)];
                string issuer = jwtSection[nameof(JwtOptions.ValidIssuer)];
                string audience = jwtSection[nameof(JwtOptions.ValidAudience)];

                byte[] securityKeyBytes = Encoding.UTF8.GetBytes(securityKey);

                options.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuerSigningKey = true,
                    IssuerSigningKey = new SymmetricSecurityKey(securityKeyBytes),
                    ValidateIssuer = true,
                    ValidIssuer = issuer,
                    ValidateAudience = true,
                    ValidAudience = audience,
                    ValidateLifetime = true,
                    ClockSkew = TimeSpan.Zero
                };
            });

        builder.Services.AddAuthorization();

        // --- AGREGAR ESTO  PARA HABILITAR SWAGGER CON AUTENTICACIÓN JWT ---
        builder.Services.AddEndpointsApiExplorer();
        builder.Services.AddSwaggerGenBearer();

        return builder.Build();
    }

    public static WebApplication ConfigureWebApplication(this WebApplication app)
    {
        // --- AGREGAR ESTO  PARA HABILITAR SWAGGER CON AUTENTICACIÓN JWT ---
        if (app.Environment.IsDevelopment())
        {
            app.UseSwagger();
            app.UseSwaggerUI();
        }

        string webRootPath = app.Environment.WebRootPath ??
            Path.Combine(app.Environment.ContentRootPath, "wwwroot");
        string angularBrowserOutputPath = Path.Combine(webRootPath, "browser");

        app.UseExceptionHandler(builder => { });

        //app.UseHttpsRedirection();

        if (Directory.Exists(angularBrowserOutputPath))
        {
            var browserFileProvider = new PhysicalFileProvider(angularBrowserOutputPath);
            app.UseDefaultFiles(new DefaultFilesOptions
            {
                FileProvider = browserFileProvider
            });
            app.UseStaticFiles(new StaticFileOptions
            {
                FileProvider = browserFileProvider
            });
        }
        else
        {
            app.UseDefaultFiles();
            app.UseStaticFiles();
        }

        app.UseCors();
        app.UseAuthentication();
        app.UseAuthorization();

        app.MapNorthWindSalesEndPoints();

        app.MapFallback(async context =>
        {
            string indexPath = Directory.Exists(angularBrowserOutputPath)
                ? Path.Combine(angularBrowserOutputPath, "index.html")
                : Path.Combine(webRootPath, "index.html");

            context.Response.ContentType = "text/html; charset=utf-8";
            await context.Response.SendFileAsync(indexPath);
        });

        return app;
    }
}
