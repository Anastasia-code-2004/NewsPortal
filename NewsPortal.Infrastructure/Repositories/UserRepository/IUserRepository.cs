using NewsPortal.Domain.Entities;

namespace NewsPortal.Infrastructure.Repositories.UserRepository
{
    public interface IUserRepository
    {
        Task<User?> GetByEmailAsync(string email);
        Task<User?> GetByIdAsync(int id);

        Task AddAsync(User user);
    }
}
