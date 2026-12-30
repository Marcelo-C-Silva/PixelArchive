using Microsoft.EntityFrameworkCore;
using PixelArchive.Domain.Entities;

namespace PixelArchive.Infrastructure.Data;

public class PixelArchiveDbContext(DbContextOptions<PixelArchiveDbContext> options) : DbContext(options)
{
    public DbSet<Game> Games => Set<Game>();
    public DbSet<Platform> Platforms => Set<Platform>();
    public DbSet<VisitorCount> VisitorCounts => Set<VisitorCount>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Game>(game =>
        {
            game.HasIndex(g => g.IgdbId).IsUnique();
            game.HasIndex(g => g.Name);
            game.Property(g => g.Name).HasMaxLength(500);
            game.Property(g => g.CoverUrl).HasMaxLength(500);

            game.HasMany(g => g.Platforms)
                .WithMany(p => p.Games)
                .UsingEntity(
                    "GamePlatforms",
                    r => r.HasOne(typeof(Platform)).WithMany().HasForeignKey("PlatformId"),
                    l => l.HasOne(typeof(Game)).WithMany().HasForeignKey("GameId"),
                    j => j.HasKey("GameId", "PlatformId"));
        });

        modelBuilder.Entity<Platform>(platform =>
        {
            platform.HasIndex(p => p.IgdbId).IsUnique();
            platform.Property(p => p.Name).HasMaxLength(200);
            platform.Property(p => p.LogoUrl).HasMaxLength(500);
        });

        modelBuilder.Entity<VisitorCount>().HasData(new VisitorCount { Id = VisitorCount.SingleId });
    }
}
