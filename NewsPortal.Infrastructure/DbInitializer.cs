using NewsPortal.Domain.Entities;

namespace NewsPortal.Infrastructure
{
    public static class DbInitializer
    {
        public static async Task Seed(AppDbContext context)
        {
            if (!context.Users.Any())
            {
                var admin = new User
                {
                    Email = "admin@example.com",
                    PasswordHash = BCrypt.Net.BCrypt.HashPassword("admin123")
                };

                context.Users.Add(admin);
                await context.SaveChangesAsync();
            }
        }
    }
}