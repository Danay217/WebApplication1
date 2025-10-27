using Microsoft.EntityFrameworkCore;
using System.Diagnostics.CodeAnalysis;
// Удалена: using WebApplication1.Models;
// Если ApplicationDbContext находится в пространстве имен WebApplication1.Models, 
// то ему не нужно явно указывать using WebApplication1.Models;

namespace WebApplication1.Models
{
    // Класс контекста базы данных, наследуемый от DbContext
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext([NotNull] DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        // Наборы данных (DbSet) для ваших моделей
        public DbSet<ContactMessage> ContactMessages { get; set; } = default!;
        public DbSet<NewsPost> NewsPosts { get; set; } = default!;

        // Метод для настройки конфигурации моделей 
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
        }
    }
}
