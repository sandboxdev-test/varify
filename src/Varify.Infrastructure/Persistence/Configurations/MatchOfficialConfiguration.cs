using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Varify.Domain.Entities;

namespace Varify.Infrastructure.Persistence.Configurations;

public class MatchOfficialConfiguration : IEntityTypeConfiguration<MatchOfficial>
{
    public void Configure(EntityTypeBuilder<MatchOfficial> builder)
    {
        builder.ToTable("MatchOfficials");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.FullName)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(x => x.Type)
            .HasConversion<string>()
            .HasMaxLength(20);

        builder.HasIndex(x => new { x.Type, x.FullName })
            .IsUnique();
    }
}
