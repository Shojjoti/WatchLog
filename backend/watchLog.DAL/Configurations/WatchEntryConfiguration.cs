using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using WatchLog.DAL.Model;

namespace WatchLog.DAL.Configurations;

public class WatchEntryConfiguration : IEntityTypeConfiguration<WatchEntry>
{
    public void Configure(EntityTypeBuilder<WatchEntry> builder)
    {
        builder.ToTable("WatchEntries");

        builder.HasKey(w => w.Id);

        builder.Property(w => w.Status)
            .IsRequired()
            .HasConversion<int>();

        builder.Property(w => w.CurrentSeason);

        builder.Property(w => w.CurrentEpisode);

        builder.Property(w => w.StartedAt);

        builder.Property(w => w.CompletedAt);

        builder.Property(w => w.CreatedAt)
            .IsRequired();

        builder.Property(w => w.UpdatedAt)
            .IsRequired();

        builder.HasOne(w => w.User)
            .WithMany(u => u.WatchEntries)
            .HasForeignKey(w => w.UserId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(w => w.Media)
            .WithMany(m => m.WatchEntries)
            .HasForeignKey(w => w.MediaId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasIndex(w => new { w.UserId, w.MediaId })
            .IsUnique();
    }
}