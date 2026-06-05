using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using ZinkFutbol.Domain.Entities;
using ZinkFutbol.Infrastructure.Identity;

namespace ZinkFutbol.Infrastructure.Persistence;

public class ZinkFutbolDbContext : IdentityDbContext<ApplicationUser>
{
    public ZinkFutbolDbContext(DbContextOptions<ZinkFutbolDbContext> options)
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

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        builder.ApplyConfigurationsFromAssembly(typeof(ZinkFutbolDbContext).Assembly);
    }
}