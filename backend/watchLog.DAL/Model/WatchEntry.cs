using WatchLog.DAL.Enums;

namespace WatchLog.DAL.Model;

public class WatchEntry
{
    public Guid Id { get; set; } = Guid.NewGuid();

    public Guid UserId { get; set; }

    public Guid MediaId { get; set; }

    public WatchStatus Status { get; set; }

    public int? CurrentSeason { get; set; }

    public int? CurrentEpisode { get; set; }

    public DateTime? StartedAt { get; set; }

    public DateTime? CompletedAt { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

    public User User { get; set; } = null!;

    public Media Media { get; set; } = null!;
}