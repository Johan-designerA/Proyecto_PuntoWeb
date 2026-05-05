namespace NorthWind.Sales.Backend.DataContext.EFCore.Configurations;

internal class CountryConfiguration : IEntityTypeConfiguration<Country>
{
    public void Configure(EntityTypeBuilder<Country> builder)
    {
        builder.Property(c => c.Name)
            .IsRequired()
            .HasMaxLength(80);

        builder.HasIndex(c => c.Name)
            .IsUnique();

        builder.HasData(
            new Country { Id = 1, Name = "Ecuador" },
            new Country { Id = 2, Name = "United States" });
    }
}

internal class CityConfiguration : IEntityTypeConfiguration<City>
{
    public void Configure(EntityTypeBuilder<City> builder)
    {
        builder.Property(c => c.Name)
            .IsRequired()
            .HasMaxLength(80);

        builder.HasOne(c => c.Country)
            .WithMany(c => c.Cities)
            .HasForeignKey(c => c.CountryId);

        builder.HasData(
            new City { Id = 1, Name = "Quito", CountryId = 1 },
            new City { Id = 2, Name = "Guayaquil", CountryId = 1 },
            new City { Id = 3, Name = "New York", CountryId = 2 });
    }
}

internal class PostalCodeConfiguration : IEntityTypeConfiguration<PostalCode>
{
    public void Configure(EntityTypeBuilder<PostalCode> builder)
    {
        builder.Property(p => p.Code)
            .IsRequired()
            .HasMaxLength(10);

        builder.HasOne(p => p.City)
            .WithMany(c => c.PostalCodes)
            .HasForeignKey(p => p.CityId);

        builder.HasData(
            new PostalCode { Id = 1, Code = "170150", CityId = 1 },
            new PostalCode { Id = 2, Code = "090101", CityId = 2 },
            new PostalCode { Id = 3, Code = "10001", CityId = 3 });
    }
}
