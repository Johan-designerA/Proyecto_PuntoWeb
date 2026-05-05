
namespace NorthWind.Sales.Backend.DataContext.EFCore.Configurations;

internal class ProductConfiguration :
IEntityTypeConfiguration<Product>
{
    public void Configure(EntityTypeBuilder<Product> builder)
    {
        builder.Property(p => p.Name)
        .IsRequired()
        .HasMaxLength(40);
        builder.Property(p => p.UnitPrice)
        .HasPrecision(8, 2);
        builder.Property(p => p.Estado)
        .HasDefaultValue(false);
        builder.Property(p => p.Iva)
        .HasPrecision(8, 2);
        builder.HasData(
        new Product
        {
            Id = 1,
            Name = "Chai",
            UnitPrice = 35,
            UnitsInStock = 20,
            Estado = false,
            Iva = 0.15m
        },
        new Product
        {
            Id = 2,
            Name = "Chang",
            UnitPrice = 55,
            UnitsInStock = 0,
            Estado = false,
            Iva = 0.15m
        },
        new Product
        {
            Id = 3,
            Name = "Aniseed Syrup",
            UnitPrice = 65,
            UnitsInStock = 20,
            Estado = false,
            Iva = 0.15m
        },
        new Product
        {
            Id = 4,
            Name = "Chef Anton's Cajun Seasoning",
            UnitPrice = 75,
            UnitsInStock = 40,
            Estado = false,
            Iva = 0.15m
        },
        new Product
        {
            Id = 5,
            Name = "Chef Anton's Gumbo Mix",
            UnitPrice = 50,
            UnitsInStock = 20,
            Estado = false,
            Iva = 0.15m
        });
    }
}
