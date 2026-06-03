using DataAccess.Models;
using Microsoft.EntityFrameworkCore;

namespace DataAccess
{
    public class AppDbContext : DbContext
    {
        public DbSet<Product> Products { get; set; } = null!;
        public DbSet<Client> Clients { get; set; } = null!;
        public DbSet<Order> Orders { get; set; } = null!;

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            // Здесь указывается твоя строка подключения к PostgreSQL
            optionsBuilder.UseNpgsql("Host=localhost;Database=shoe_db;Username=postgres;Password=123456789");
        }
    }
}
