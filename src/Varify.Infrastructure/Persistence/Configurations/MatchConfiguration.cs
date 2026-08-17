using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Varify.Domain.Entities;
using Varify.Domain.Enums;

namespace Varify.Infrastructure.Persistence.Configurations;

public class MatchConfiguration : IEntityTypeConfiguration<Match>
{
    public void Configure(EntityTypeBuilder<Match> builder)
    {
        builder.ToTable("Matches");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.StadiumName)
            .HasMaxLength(150);

        builder.Property(x => x.RefereeName)
            .HasMaxLength(100);

        builder.Property(x => x.VarRefereeName)
            .HasMaxLength(100);

        builder.Property(x => x.AssistantReferee1Name)
            .HasMaxLength(100);

        builder.Property(x => x.AssistantReferee2Name)
            .HasMaxLength(100);

        builder.Property(x => x.FourthOfficialName)
            .HasMaxLength(100);

        builder.Property(x => x.AvarRefereeName)
            .HasMaxLength(100);

        builder.Property(x => x.ObserverName)
            .HasMaxLength(100);

        builder.Property(x => x.Delegate1Name)
            .HasMaxLength(100);

        builder.Property(x => x.Delegate2Name)
            .HasMaxLength(100);

        builder.Property(x => x.Delegate3Name)
            .HasMaxLength(100);

        builder.Property(x => x.Delegate4Name)
            .HasMaxLength(100);

        builder.Property(x => x.Status)
            .HasConversion<string>()
            .HasMaxLength(30);

        builder.Property(x => x.Visibility)
            .HasConversion<string>()
            .HasMaxLength(30)
            .HasDefaultValue(MatchVisibility.ZinkOnly);

        builder.HasOne(x => x.Season)
            .WithMany(x => x.Matches)
            .HasForeignKey(x => x.SeasonId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.HomeTeam)
            .WithMany(x => x.HomeMatches)
            .HasForeignKey(x => x.HomeTeamId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.AwayTeam)
            .WithMany(x => x.AwayMatches)
            .HasForeignKey(x => x.AwayTeamId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.Property(x => x.ExternalId)
            .HasMaxLength(50);

        builder.HasIndex(x => x.ExternalId)
            .IsUnique()
            .HasFilter("\"ExternalId\" IS NOT NULL");

        builder.HasIndex(x => x.MatchDate);
        builder.HasIndex(x => new { x.HomeTeamId, x.AwayTeamId, x.MatchDate });
    }
}
