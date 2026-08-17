using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Varify.Domain.Entities;

namespace Varify.Infrastructure.Persistence.Configurations;

public class TeamStandingConfiguration : IEntityTypeConfiguration<TeamStanding>
{
    public void Configure(EntityTypeBuilder<TeamStanding> builder)
    {
        builder.ToTable("TeamStandings");

        builder.HasKey(x => x.Id);

        builder.HasOne(x => x.Season)
            .WithMany()
            .HasForeignKey(x => x.SeasonId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.Team)
            .WithMany()
            .HasForeignKey(x => x.TeamId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(x => new { x.SeasonId, x.TeamId })
            .IsUnique();

        builder.HasIndex(x => new { x.SeasonId, x.Rank });
    }
}
