using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using WashBook.Api.Models;

namespace WashBook.Api.Persistence.Configurations;

public class ServiceConfiguration : IEntityTypeConfiguration<Service>
{
    public void Configure(EntityTypeBuilder<Service> builder)
    {
        builder.ToTable("Services", t =>
        {
            t.HasCheckConstraint("CK_Services_Price", """ "Price" BETWEEN 500.00 AND 4999.99 """);
            t.HasCheckConstraint("CK_Services_DurationMinutes", """ "DurationMinutes" BETWEEN 30 AND 300 """);
        });

        builder.HasKey(b => b.Id);

        builder.Property(b => b.Name)
            .HasMaxLength(100)
            .IsRequired();

        builder.Property(b => b.Price)
            .HasPrecision(6, 2);

        builder.HasData(
            new Service { Id = 1, Name = "Car Wash", Price = 1000.00m, DurationMinutes = 30 },
            new Service { Id = 2, Name = "Interior Cleaning", Price = 750.00m, DurationMinutes = 60 },
            new Service { Id = 3, Name = "Waxing", Price = 2000.00m, DurationMinutes = 45 }
      );

    }
}
