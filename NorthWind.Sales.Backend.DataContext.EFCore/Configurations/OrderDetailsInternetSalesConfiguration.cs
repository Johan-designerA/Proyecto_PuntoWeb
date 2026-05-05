namespace NorthWind.Sales.Backend.DataContext.EFCore.Configurations;

internal class OrderDetailsInternetSalesConfiguration : IEntityTypeConfiguration<OrderDetailsInternetSales>
{
    public void Configure(EntityTypeBuilder<OrderDetailsInternetSales> builder)
    {
        builder.HasKey(d => new { d.OrderInternetSalesId, d.ProductId });
        builder.Property(d => d.UnitPrice).HasPrecision(8, 2);

        builder.HasOne(d => d.OrderInternetSales)
            .WithMany()
            .HasForeignKey(d => d.OrderInternetSalesId);

        builder.HasOne<Product>()
            .WithMany()
            .HasForeignKey(d => d.ProductId);
    }
}
