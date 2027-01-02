
using WatchLog.DAL.Model;

namespace WatchLog.DAL.Repositories.Interfaces;

public interface IReviewRepository
{
    Task<Review?> GetByIdAsync(Guid id);
    Task<List<Review>> GetByMediaIdAsync(Guid mediaId);
    Task<Review?> GetByUserAndMediaAsync(Guid userId, Guid mediaId);
    Task<Review> AddAsync(Review review);
    Task UpdateAsync(Review review);
    Task DeleteAsync(Review review);
}
