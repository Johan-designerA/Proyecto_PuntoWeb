namespace NorthWind.Sales.Backend.DataContext.EFCore.DataContexts;

internal class NorthWindSalesContextFactory :
IDesignTimeDbContextFactory<NorthWindSalesContext>
{
    public NorthWindSalesContext CreateDbContext(string[] args)
    {
        IOptions<DBOptions> dbOptions =
        Microsoft.Extensions.Options.Options.Create(
        new DBOptions()
        {
            ConnectionString = "Server=(localdb)\\MSSQLLocalDB;Database=NorthWindDB;Trusted_Connection=True;TrustServerCertificate=True;",
            DomainLogsConnectionString = "Server=(localdb)\\MSSQLLocalDB;Database=NorthWindLogsDB;Trusted_Connection=True;TrustServerCertificate=True;"

        });
        return new NorthWindSalesContext(dbOptions);
    }
}
