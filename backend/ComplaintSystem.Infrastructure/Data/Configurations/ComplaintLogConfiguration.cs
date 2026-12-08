using ComplaintSystem.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ComplaintSystem.Infrastructure.Data.Configurations;

// Defines the ComplaintLogs table: column sizes, a lookup index, and links to Complaints and Users.
public class ComplaintLogConfiguration : IEntityTypeConfiguration<ComplaintLog>
{
    public void Configure(EntityTypeBuilder<ComplaintLog> builder)
    {
        builder.ToTable("ComplaintLogs");

        builder.HasKey(l => l.Id);

        builder.Property(l => l.ActionDate).IsRequired();
        builder.Property(l => l.ComplaintNumber).IsRequired().HasMaxLength(20);
        builder.Property(l => l.SubmittedBy).IsRequired().HasMaxLength(100);
        builder.Property(l => l.ActionType).IsRequired().HasMaxLength(20);
        builder.Property(l => l.ActionBy).IsRequired().HasMaxLength(100);
        builder.Property(l => l.Details).IsRequired().HasMaxLength(1000);

        // Makes "show me one complaint's history" fast.
        builder.HasIndex(l => new { l.ComplaintId, l.ActionDate });

        // Restrict = a complaint or a user cannot be deleted while log rows point to them.
        builder.HasOne(l => l.Complaint)
            .WithMany()
            .HasForeignKey(l => l.ComplaintId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(l => l.ActionByUser)
            .WithMany()
            .HasForeignKey(l => l.ActionByUserId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
