using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NoCodeRequests.Domain.Entities;

namespace NoCodeRequests.Infrastructure.Persistence.Configurations;

public class FormSubmissionConfiguration : IEntityTypeConfiguration<FormSubmission>
{
    public void Configure(EntityTypeBuilder<FormSubmission> builder)
    {
        builder.ToTable("form_submissions");
        builder.HasKey(x => x.Id);

        builder.Property(x => x.DataJson).IsRequired().HasColumnType("jsonb");
        builder.Property(x => x.Status).HasConversion<string>().HasMaxLength(32).IsRequired();

        builder.HasIndex(x => x.Status);
        builder.HasIndex(x => x.FormDefinitionId);
        builder.HasIndex(x => new { x.SubmittedByUserId, x.Status });

        builder.HasOne(x => x.FormDefinition)
            .WithMany(f => f.Submissions)
            .HasForeignKey(x => x.FormDefinitionId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.SubmittedByUser)
            .WithMany()
            .HasForeignKey(x => x.SubmittedByUserId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
