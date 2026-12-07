using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using WashBook.Api.Models;

namespace WashBook.Api.Persistence.Configurations;

public class CustomerConfiguration : IEntityTypeConfiguration<Customer>
{
    public void Configure(EntityTypeBuilder<Customer> builder)
    {
        builder.HasKey(b => b.Id);
        builder.HasIndex(b => b.Email).IsUnique();

        builder.Property(b => b.FirstName).HasMaxLength(100).IsRequired();
        builder.Property(b => b.LastName).HasMaxLength(100).IsRequired();
        builder.Property(b => b.PhoneNumber).HasMaxLength(100).IsRequired();
        builder.Property(b => b.Email).HasMaxLength(100).IsRequired();
        builder.Property(b => b.Address).HasMaxLength(100).IsRequired();

        builder.HasOne(b => b.City)
            .WithMany()
            .HasForeignKey(b => b.CityId)
            .OnDelete(DeleteBehavior.Restrict);

    }
}