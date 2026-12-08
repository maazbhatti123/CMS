using ComplaintSystem.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ComplaintSystem.Infrastructure.Data.Configurations;

// Defines SQL Server column lengths, unique ticket numbers, and foreign keys for Complaints.
public class ComplaintConfiguration : IEntityTypeConfiguration<Complaint>
{
    public void Configure(EntityTypeBuilder<Complaint> builder)
    {
        builder.ToTable("Complaints");

        builder.HasKey(c => c.Id);

        builder.Property(c => c.ComplaintNumber)
            .IsRequired()
            .HasMaxLength(20);

        // Database-level unique index prevents duplicate CMP-YYYY-XXXX numbers even under concurrent requests.
        builder.HasIndex(c => c.ComplaintNumber)
            .IsUnique();

        builder.Property(c => c.Subject)
            .IsRequired()
            .HasMaxLength(150);

        builder.Property(c => c.Description)
            .IsRequired()
            .HasMaxLength(2000);

        // Storing enum as readable text makes database inspection easier without losing C# type safety.
        builder.Property(c => c.Status)
            .IsRequired()
            .HasConversion<string>()
            .HasMaxLength(20);

        builder.Property(c => c.SubmissionDate)
            .IsRequired();

        builder.Property(c => c.UpdatedAt)
            .IsRequired();

        // Restrict delete avoids SQL Server "multiple cascade paths" errors when two FKs point to Users.
        builder.HasOne(c => c.SubmittedByUser)
            .WithMany(u => u.Complaints)
            .HasForeignKey(c => c.SubmittedByUserId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(c => c.StatusUpdatedByUser)
            .WithMany()
            .HasForeignKey(c => c.StatusUpdatedByUserId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
