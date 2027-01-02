
using WatchLog.DAL.Model;

namespace WatchLog.DAL.Repositories.Interfaces;

public interface IMediaRepository
{
    Task<Media?> GetByIdAsync(Guid id);
    Task<List<Media>> GetAllAsync();
    Task<Media> AddAsync(Media media);
    Task UpdateAsync(Media media);
    Task DeleteAsync(Media media);
}
