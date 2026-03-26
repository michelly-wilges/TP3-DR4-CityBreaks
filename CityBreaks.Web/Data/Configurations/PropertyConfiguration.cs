using CityBreaks.Web.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CityBreaks.Web.Data.Configurations
{
    public class PropertyConfiguration : IEntityTypeConfiguration<Property>
    {
        public void Configure(EntityTypeBuilder<Property> builder)
        {
            builder.Property(p => p.Name)
                .HasMaxLength(200)
                .HasColumnName("property_name");

            builder.Property(p => p.PricePerNight)
                .HasColumnName("price_per_night")
                .HasColumnType("decimal(10,2)");

            builder.Property(p => p.DeletedAt)
                .HasColumnName("deleted_at");

            builder.HasData(
                new Property { Id = 1, Name = "Apartamento Alfama", PricePerNight = 120.00m, CityId = 1 },
                new Property { Id = 2, Name = "Hotel Ribeira", PricePerNight = 95.00m, CityId = 2 },
                new Property { Id = 3, Name = "Suite Gran Via", PricePerNight = 150.00m, CityId = 3 },
                new Property { Id = 4, Name = "Palazzo Centro", PricePerNight = 200.00m, CityId = 4 },
                new Property { Id = 5, Name = "Hotel Guest", PricePerNight = 75.00m, CityId = 5 }

            );
        }
    }
}