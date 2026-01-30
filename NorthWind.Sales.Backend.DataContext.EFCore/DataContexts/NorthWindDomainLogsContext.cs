
namespace NorthWind.Sales.Backend.DataContext.EFCore.DataContexts;
internal class NorthWindDomainLogsContext(IOptions<DBOptions> dbOptions)
: DbContext
{
    public DbSet<DomainLog> DomainLogs { get; set; }
    protected override void OnConfiguring(
    DbContextOptionsBuilder optionsBuilder)
    {
        optionsBuilder.UseSqlServer(
        dbOptions.Value.DomainLogsConnectionString);
    }
}