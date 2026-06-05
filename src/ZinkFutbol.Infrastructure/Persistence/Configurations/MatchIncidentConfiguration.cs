using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ZinkFutbol.Domain.Entities;

namespace ZinkFutbol.Infrastructure.Persistence.Configurations;

public class MatchIncidentConfiguration : IEntityTypeConfiguration<MatchIncident>
{
    public void Configure(EntityTypeBuilder<MatchIncident> builder)
    {
        builder.ToTable("MatchIncidents");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.CreatedByUserId)
            .IsRequired()
            .HasMaxLength(450);

        builder.Property(x => x.ApprovedByUserId)
            .HasMaxLength(450);

        builder.Property(x => x.Title)
            .IsRequired()
            .HasMaxLength(200);

        builder.Property(x => x.Description)
            .IsRequired()
            .HasMaxLength(2000);

        builder.Property(x => x.IncidentType)
            .HasConversion<string>()
            .HasMaxLength(50);

        builder.Property(x => x.RefereeDecision)
            .HasConversion<string>()
            .HasMaxLength(50);

        builder.Property(x => x.VarDecision)
            .HasConversion<string>()
            .HasMaxLength(50);

        builder.Property(x => x.Status)
            .HasConversion<string>()
            .HasMaxLength(50);

        builder.HasOne(x => x.Match)
            .WithMany(x => x.Incidents)
            .HasForeignKey(x => x.MatchId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasIndex(x => x.MatchId);
        builder.HasIndex(x => x.Status);
        builder.HasIndex(x => x.CreatedByUserId);
    }
}