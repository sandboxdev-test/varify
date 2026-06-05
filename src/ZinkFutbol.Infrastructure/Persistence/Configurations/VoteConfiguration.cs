using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ZinkFutbol.Domain.Entities;

namespace ZinkFutbol.Infrastructure.Persistence.Configurations;

public class VoteConfiguration : IEntityTypeConfiguration<Vote>
{
    public void Configure(EntityTypeBuilder<Vote> builder)
    {
        builder.ToTable("Votes");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.UserId)
            .IsRequired()
            .HasMaxLength(450);

        builder.Property(x => x.VoteType)
            .HasConversion<string>()
            .HasMaxLength(20);

        builder.HasOne(x => x.MatchIncident)
            .WithMany(x => x.Votes)
            .HasForeignKey(x => x.MatchIncidentId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasIndex(x => new { x.MatchIncidentId, x.UserId })
            .IsUnique();

        builder.HasIndex(x => x.UserId);
    }
}