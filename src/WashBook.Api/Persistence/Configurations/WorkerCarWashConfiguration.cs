using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using WashBook.Api.Models;

namespace WashBook.Api.Persistence.Configurations;

public class WorkerCarWashConfiguration : IEntityTypeConfiguration<WorkerCarWash>
{
    public void Configure(EntityTypeBuilder<WorkerCarWash> builder)
    {
        builder.HasKey(e => new{e.WorkerId, e.Shift});

        builder.ToTable("WorkerCarWashes", t =>
        {
            t.HasCheckConstraint("CK_WorkerCarWashes_Shift", """ "Shift" IN ('Morning','Afternoon','Night')""");
        });

        builder.HasOne(b => b.CarWash)
            .WithMany()
            .HasForeignKey(b => b.CarWashId)
            .OnDelete(DeleteBehavior.Restrict);


        builder.HasOne(b => b.Worker)
            .WithMany()
            .HasForeignKey(b => b.WorkerId)
            .OnDelete(DeleteBehavior.Restrict);    

        builder.Property(e => e.Shift)
            .HasConversion<string>()
            .HasMaxLength(100);
    }
}