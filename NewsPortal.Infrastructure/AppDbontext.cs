using Microsoft.EntityFrameworkCore;
using NewsPortal.Domain.Entities;

namespace NewsPortal.Infrastructure
{
    public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
    {
        public DbSet<User> Users { get; set; }
        public DbSet<News> News { get; set; }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.Entity<User>(entity =>
            {
                entity.Property(u => u.Email)
                      .IsRequired()
                      .HasMaxLength(100);

                entity.HasIndex(u => u.Email)
                      .IsUnique();

                entity.Property(u => u.PasswordHash)
                      .IsRequired();
            });
            modelBuilder.Entity<News>(entity =>
            {
                entity.Property(n => n.ImagePath)
                      .IsRequired()
                      .HasMaxLength(100);

                entity.Property(n => n.TitleRu)
                      .IsRequired()
                      .HasMaxLength(200);

                entity.Property(n => n.SubtitleRu)
                      .IsRequired()
                      .HasMaxLength(200);

                entity.Property(n => n.TextRu)
                      .IsRequired()
                      .HasMaxLength(1000);

                entity.Property(n => n.TitleEn)
                      .IsRequired()
                      .HasMaxLength(200);

                entity.Property(n => n.SubtitleEn)
                      .IsRequired()
                      .HasMaxLength(200);

                entity.Property(n => n.TextEn)
                      .IsRequired()
                      .HasMaxLength(1000);
            });
        }
    }
}
