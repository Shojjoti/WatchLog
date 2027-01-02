using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using WatchLog.DAL.Model;

namespace WatchLog.DAL.Configurations;

public class MediaConfiguration : IEntityTypeConfiguration<Media>
{
    public void Configure(EntityTypeBuilder<Media> builder)
    {
        builder.ToTable("Media");

        builder.HasKey(m => m.Id);

        builder.Property(m => m.Title)
            .IsRequired()
            .HasMaxLength(200);

        builder.Property(m => m.Description)
            .HasMaxLength(2000);

        builder.Property(m => m.MediaType)
            .IsRequired()
            .HasConversion<int>();

        builder.Property(m => m.ReleaseYear);

        builder.Property(m => m.PosterUrl)
            .HasMaxLength(500);

        builder.Property(m => m.Duration);

        builder.Property(m => m.TotalSeasons);

        builder.Property(m => m.CreatedAt)
            .IsRequired();

        builder.HasMany(m => m.WatchEntries)
            .WithOne(w => w.Media)
            .HasForeignKey(w => w.MediaId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasMany(m => m.Reviews)
            .WithOne(r => r.Media)
            .HasForeignKey(r => r.MediaId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}