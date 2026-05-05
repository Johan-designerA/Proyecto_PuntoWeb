
namespace NorthWind.Sales.Backend.DataContext.EFCore.Configurations;
internal class CustomerConfiguration :
IEntityTypeConfiguration<Customer>
{
    public void Configure(EntityTypeBuilder<Customer> builder)
    {
        builder
        .Property(c => c.Id)
        .HasMaxLength(5)
        .IsFixedLength();
        builder.Property(c => c.Name)
        .IsRequired()
        .HasMaxLength(40);
        builder.Property(c => c.LastName)
     .IsRequired()
     .HasMaxLength(40);
        builder.Property(c => c.CurrentBalance)
        .HasPrecision(8, 2);
        builder.Property(c => c.Estado)
        .HasDefaultValue(false);
       
    }
}
