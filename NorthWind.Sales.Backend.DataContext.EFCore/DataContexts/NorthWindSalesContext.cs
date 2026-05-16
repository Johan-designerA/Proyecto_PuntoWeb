namespace NorthWind.Sales.Backend.DataContext.EFCore.DataContexts;

internal class NorthWindSalesContext(IOptions<DBOptions> dbOptions) : DbContext 
{
    public DbSet<Order> Orders { get; set; }
    public DbSet<Repositories.Entities.OrderDetail> OrderDetails { get; set; }
    public DbSet<OrderInternetSales> OrderInternetSales { get; set; }
    public DbSet<OrderDetailsInternetSales> OrderDetailsInternetSales { get; set; }
    public DbSet<Customer> Customers { get; set; }
    public DbSet<Product> Products { get; set; }
    public DbSet<Country> Countries { get; set; }
    public DbSet<City> Cities { get; set; }
    public DbSet<PostalCode> PostalCodes { get; set; }
    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        //base.OnConfiguring(optionsBuilder);
        optionsBuilder.UseSqlServer(dbOptions.Value.ConnectionString);
    }

    // Permite a las herramientas de Entity Framework Core aplicar la configuración de las entidades.
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        //base.OnModelCreating(modelBuilder);
        modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());
    }

    public override int SaveChanges()
    {
        ApplyCustomerBlockingRule();
        return base.SaveChanges();
    }

    public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        ApplyCustomerBlockingRule();
        return base.SaveChangesAsync(cancellationToken);
    }

    private void ApplyCustomerBlockingRule()
    {
        foreach (var entry in ChangeTracker.Entries<Customer>()
            .Where(e => e.State is EntityState.Added or EntityState.Modified))
        {
            // Solo aplicamos la regla automática si el estado NO ha sido 
            // modificado explícitamente a 'false' (borrado lógico) en esta operación.
            if (entry.Property(x => x.Estado).IsModified && entry.Entity.Estado == false)
            {
                continue;
            }
            entry.Entity.Estado = entry.Entity.CurrentBalance <= 0;
        }
    }
}
