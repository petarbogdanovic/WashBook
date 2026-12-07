using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using WashBook.Api.Models;

namespace WashBook.Api.Persistence.Configurations;

public class CityConfiguration : IEntityTypeConfiguration<City>
{
    public void Configure(EntityTypeBuilder<City> builder)
    {

        builder.HasKey(b => b.Id);

        builder.HasIndex(b => b.Name).IsUnique();
        builder.Property(b => b.Name)
            .HasMaxLength(100)
            .IsRequired();

        builder.HasData(
           new City { Id = 1, Name = "Beograd" },
           new City { Id = 2, Name = "Niš" },
           new City { Id = 3, Name = "Novi Sad" },
           new City { Id = 4, Name = "Kragujevac" }
       );

    }
}