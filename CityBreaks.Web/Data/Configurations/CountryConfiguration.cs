using CityBreaks.Web.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CityBreaks.Web.Data.Configurations
{
    public class CountryConfiguration : IEntityTypeConfiguration<Country>
    {
        public void Configure(EntityTypeBuilder<Country> builder)
        {
            builder.Property(c => c.CountryName)
                .HasMaxLength(100)
                .HasColumnName("country_name");

            builder.Property(c => c.CountryCode)
                .HasMaxLength(2)
                .HasColumnName("country_code");

            builder.HasData(
                new Country { Id = 1, CountryCode = "PT", CountryName = "Portugal" },
                new Country { Id = 2, CountryCode = "ES", CountryName = "Espanha" },
                new Country { Id = 3, CountryCode = "IT", CountryName = "Itália" },
                new Country { Id = 4, CountryCode = "BR", CountryName = "Brasil" }

            );
        }
    }
}