using Microsoft.EntityFrameworkCore;
using NewsPortal.Domain.Entities;


namespace NewsPortal.Infrastructure.Repositories.NewsRepository
{
    public class NewsRepository(AppDbContext context) : INewsRepository
    {
        private readonly AppDbContext _context = context;
        public async Task AddAsync(News news)
        {
            _context.News.Add(news);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var news = await _context.News.FindAsync(id);
            if(news != null)
            {
                _context.News.Remove(news);
                await _context.SaveChangesAsync();
            }
        }

        public async Task<IEnumerable<News>> GetAllAsync()
        {
            return await _context.News.OrderByDescending(n => n.DateTime).ToListAsync();
        }
        public async Task<IEnumerable<News>> GetLatestAsync(int count)
        {
            return await _context.News.OrderByDescending(n => n.DateTime).Take(count).ToListAsync();
        }

        public async Task<News?> GetByIdAsync(int id)
        {
            return await _context.News.FindAsync(id);
        }

        public async Task UpdateAsync(News news)
        {
            _context.News.Update(news);
            await _context.SaveChangesAsync();
        }

        public async Task<IEnumerable<News>> GetRangeAsync(int skip, int take)
        {
            return await _context.News.OrderByDescending(n => n.DateTime).Skip(skip).Take(take).ToListAsync();
        }
    }
}