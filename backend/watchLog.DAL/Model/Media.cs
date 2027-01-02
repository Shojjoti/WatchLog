using WatchLog.DAL.Enums;

namespace WatchLog.DAL.Model;

public class Media
{
    public Guid Id { get; set; } = Guid.NewGuid();

    public string Title { get; set; } = string.Empty;

    public string? Description { get; set; }

    public MediaType MediaType { get; set; }

    public int? ReleaseYear { get; set; }

    public string? PosterUrl { get; set; }

    public int? Duration { get; set; }

    public int? TotalSeasons { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public ICollection<WatchEntry> WatchEntries { get; set; } = new List<WatchEntry>();

    public ICollection<Review> Reviews { get; set; } = new List<Review>();
}