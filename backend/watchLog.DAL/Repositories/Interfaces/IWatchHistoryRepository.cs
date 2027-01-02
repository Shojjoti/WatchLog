
using WatchLog.DAL.Model;

namespace WatchLog.DAL.Repositories.Interfaces;

public interface IWatchEntryRepository
{
    Task<WatchEntry?> GetByIdAsync(Guid id);
    Task<List<WatchEntry>> GetByUserIdAsync(Guid userId);
    Task<WatchEntry?> GetByUserAndMediaAsync(Guid userId, Guid mediaId);
    Task<WatchEntry> AddAsync(WatchEntry entry);
    Task UpdateAsync(WatchEntry entry);
    Task DeleteAsync(WatchEntry entry);
}
