using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Varify.Domain.Entities;

namespace Varify.Infrastructure.Persistence.Configurations;

public class SportApiUsageConfiguration : IEntityTypeConfiguration<SportApiUsage>
{
    public void Configure(EntityTypeBuilder<SportApiUsage> builder)
    {
        builder.ToTable("SportApiUsages");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.YearMonth)
            .IsRequired()
            .HasMaxLength(7);

        builder.HasIndex(x => x.YearMonth).IsUnique();
    }
}
