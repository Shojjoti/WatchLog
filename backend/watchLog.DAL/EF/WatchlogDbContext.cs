using Microsoft.EntityFrameworkCore;
using WatchLog.DAL.Model;

namespace WatchLog.DAL.EF;

public class WatchlogDbContext : DbContext
{
    public WatchlogDbContext(DbContextOptions<WatchlogDbContext> options)
        : base(options)
    {
    }

    public DbSet<User> Users => Set<User>();

    public DbSet<Media> Media => Set<Media>();

    public DbSet<WatchEntry> WatchEntries => Set<WatchEntry>();

    public DbSet<Review> Reviews => Set<Review>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.ApplyConfigurationsFromAssembly(
            typeof(WatchlogDbContext).Assembly
        );
    }
}