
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

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<DomainLog>(builder =>
        {
            builder.Property(l => l.Information).IsRequired();
            builder.Property(l => l.UserName).HasMaxLength(256);
            builder.Property(l => l.Lugar).HasMaxLength(120);
            builder.Property(l => l.Clase).HasMaxLength(120);
            builder.Property(l => l.Accion).HasMaxLength(120);
            builder.Property(l => l.Error).HasMaxLength(1000);
            builder.Property(l => l.Usuario).HasMaxLength(256);
            builder.Property(l => l.Evento).HasMaxLength(120);
        });
    }
}
