using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using WashBook.Api.Models;

namespace WashBook.Api.Persistence.Configurations;

public class WorkerConfiguration : IEntityTypeConfiguration<Worker>
{
    public void Configure(EntityTypeBuilder<Worker> builder)
    {
        builder.HasKey(b => b.Id);

        

        builder.Property(b => b.FirstName).HasMaxLength(100).IsRequired();
        builder.Property(b => b.LastName).HasMaxLength(100).IsRequired();
        builder.Property(b => b.PhoneNumber).HasMaxLength(100).IsRequired();
        builder.Property(b => b.Address).HasMaxLength(100).IsRequired();
        

    }
}