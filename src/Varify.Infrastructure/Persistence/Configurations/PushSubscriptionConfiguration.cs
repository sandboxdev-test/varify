using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Varify.Domain.Entities;

namespace Varify.Infrastructure.Persistence.Configurations;

public class PushSubscriptionConfiguration : IEntityTypeConfiguration<PushSubscription>
{
    public void Configure(EntityTypeBuilder<PushSubscription> builder)
    {
        builder.ToTable("PushSubscriptions");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.UserId)
            .IsRequired()
            .HasMaxLength(450);

        builder.Property(x => x.Endpoint)
            .IsRequired()
            .HasMaxLength(1000);

        builder.Property(x => x.P256dh)
            .IsRequired()
            .HasMaxLength(300);

        builder.Property(x => x.Auth)
            .IsRequired()
            .HasMaxLength(300);

        builder.HasIndex(x => x.UserId);
        builder.HasIndex(x => x.Endpoint)
            .IsUnique();
    }
}
