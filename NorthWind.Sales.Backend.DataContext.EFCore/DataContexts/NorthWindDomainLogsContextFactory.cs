
namespace NorthWind.Sales.Backend.DataContext.EFCore.DataContexts;

internal class NorthWindDomainLogsContextFactory :
IDesignTimeDbContextFactory<NorthWindDomainLogsContext>
{
    public NorthWindDomainLogsContext CreateDbContext(string[] args)
    {
        IOptions<DBOptions> DbOptions =
        Microsoft.Extensions.Options.Options.Create(
        new DBOptions
        {
            DomainLogsConnectionString = "Server=(localdb)\\MSSQLLocalDB;Database=NorthWindLogsDB;Trusted_Connection=True;TrustServerCertificate=True;"
        });
        return new NorthWindDomainLogsContext(DbOptions);
    }
}
