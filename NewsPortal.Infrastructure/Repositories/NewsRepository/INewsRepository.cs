using NewsPortal.Domain.Entities;


namespace NewsPortal.Infrastructure.Repositories.NewsRepository
{
    public interface INewsRepository
    {
        Task AddAsync(News news);
        Task<News?> GetByIdAsync(int id);
        Task<IEnumerable<News>> GetAllAsync();
        Task<IEnumerable<News>> GetLatestAsync(int count);
        Task<IEnumerable<News>> GetRangeAsync(int skip, int take);
        Task UpdateAsync(News news);
        Task DeleteAsync(int id);
    }
}
