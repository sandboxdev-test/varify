using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Varify.Domain.Entities;
using Varify.Domain.Enums;

namespace Varify.Infrastructure.Persistence.Configurations;

public class MediaFileConfiguration : IEntityTypeConfiguration<MediaFile>
{
    public void Configure(EntityTypeBuilder<MediaFile> builder)
    {
        builder.ToTable("MediaFiles");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.UploadedByUserId)
            .IsRequired()
            .HasMaxLength(450);

        builder.Property(x => x.FileName)
            .IsRequired()
            .HasMaxLength(255);

        builder.Property(x => x.OriginalFileName)
            .IsRequired()
            .HasMaxLength(255);

        builder.Property(x => x.FilePath)
            .IsRequired()
            .HasMaxLength(1000);

        builder.Property(x => x.FileUrl)
            .IsRequired()
            .HasMaxLength(1000);

        builder.Property(x => x.ContentType)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(x => x.MediaType)
            .HasConversion<string>()
            .HasMaxLength(30);

        builder.Property(x => x.Status)
            .HasConversion<string>()
            .HasMaxLength(30)
            .HasDefaultValue(MediaStatus.Pending);

        builder.Property(x => x.ApprovedByUserId)
            .HasMaxLength(450);

        builder.HasOne(x => x.MatchIncident)
            .WithMany(x => x.MediaFiles)
            .HasForeignKey(x => x.MatchIncidentId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasIndex(x => x.MatchIncidentId);
        builder.HasIndex(x => x.UploadedByUserId);
        builder.HasIndex(x => x.Status);
    }
}
