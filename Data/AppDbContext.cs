using Microsoft.EntityFrameworkCore;
using BookManager.Models;

namespace BookManager.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<Book> Books { get; set; }
        public DbSet<Topic> Topics { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Seed data
            modelBuilder.Entity<Topic>().HasData(
                new Topic { Id = 1, Name = "Cuộc sống" },
                new Topic { Id = 2, Name = "Lập trình" },
                new Topic { Id = 3, Name = "Sức khoẻ" }
            );

            modelBuilder.Entity<Book>().HasData(
                new Book { Id = 1, Title = "Cho tôi xin một vé đi tuổi thơ", Author = "Nguyễn Nhật Ánh", Price = 150000, TopicId = 1, Description = "Cuộc sống", ImageCover = "book1.png" },
                new Book { Id = 2, Title = "Lập trình C", Author = "TS. Lê Xuân Việt", Price = 200000, TopicId = 2, Description = "Lập trình C", ImageCover = "book3.png" },
                new Book { Id = 3, Title = "Sức khoẻ sinh sản", Author = "Bác sĩ Đào Xuân Dũng", Price = 250000, TopicId = 3, Description = "Sức khoẻ sinh sản", ImageCover = "book5.png" },
                new Book { Id = 4, Title = "Cuộc sống rất giống cuộc đời", Author = "Hoàng Hải Nguyễn", Price = 120000, TopicId = 1, Description = "Cuộc sống rất giống cuộc đời", ImageCover = "book2.png" }
            );
        }
    }
}
