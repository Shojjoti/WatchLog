using System;
using System.Collections.Generic;
using WatchLog.DAL.Model;

namespace WatchLog.DAL.Model;

public class User
{
    public Guid Id { get; set; } = Guid.NewGuid();

    public string FullName { get; set; } = string.Empty;

    public string Email { get; set; } = string.Empty;

    public string PasswordHash { get; set; } = string.Empty;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public bool IsActive { get; set; } = true;

    public ICollection<WatchEntry> WatchEntries { get; set; } = new List<WatchEntry>();

    public ICollection<Review> Reviews { get; set; } = new List<Review>();
}