using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using WashBook.Api.Models;

namespace WashBook.Api.Persistence.Configurations;

public class CarWashConfiguration : IEntityTypeConfiguration<CarWash>
{
    public void Configure(EntityTypeBuilder<CarWash> builder)
    {
        builder.HasKey(b => b.Id);
        builder.HasIndex(b => b.Address).IsUnique();

        builder.Property(b => b.Name).HasMaxLength(100).IsRequired();
        builder.Property(b => b.Address).HasMaxLength(200).IsRequired();

    }


}
