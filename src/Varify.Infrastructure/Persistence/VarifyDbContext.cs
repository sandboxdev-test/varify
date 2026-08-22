using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Varify.Domain.Entities;
using Varify.Infrastructure.Identity;
using Varify.Infrastructure.Persistence.Converters;

namespace Varify.Infrastructure.Persistence;

public class VarifyDbContext : IdentityDbContext<ApplicationUser>
{
    public VarifyDbContext(DbContextOptions<VarifyDbContext> options)
        : base(options)
    {
    }

    public DbSet<Team> Teams => Set<Team>();

    public DbSet<League> Leagues => Set<League>();

    public DbSet<Season> Seasons => Set<Season>();

    public DbSet<Match> Matches => Set<Match>();

    public DbSet<MatchIncident> MatchIncidents => Set<MatchIncident>();

    public DbSet<Comment> Comments => Set<Comment>();

    public DbSet<Vote> Votes => Set<Vote>();

    public DbSet<MediaFile> MediaFiles => Set<MediaFile>();

    public DbSet<AuditLog> AuditLogs => Set<AuditLog>();

    public DbSet<SportApiUsage> SportApiUsages => Set<SportApiUsage>();

    public DbSet<TeamStanding> TeamStandings => Set<TeamStanding>();

    public DbSet<MatchOfficial> MatchOfficials => Set<MatchOfficial>();

    public DbSet<PushSubscription> PushSubscriptions => Set<PushSubscription>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        builder.ApplyConfigurationsFromAssembly(typeof(VarifyDbContext).Assembly);
    }

    protected override void ConfigureConventions(ModelConfigurationBuilder configurationBuilder)
    {
        base.ConfigureConventions(configurationBuilder);

        configurationBuilder.Properties<DateTime>().HaveConversion<UtcDateTimeConverter>();
        configurationBuilder.Properties<DateTime?>().HaveConversion<UtcNullableDateTimeConverter>();
    }
}
