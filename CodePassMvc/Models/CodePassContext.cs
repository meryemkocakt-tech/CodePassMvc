using System.Data.Entity;

namespace CodePassMvc.Models
{
    public class CodePassContext : DbContext
    {
        // İstersen connection string adını buraya verebilirsin:
        // public CodePassContext() : base("CodePassContext") { }

        // 🔹 Kullanıcı tablosu
        public DbSet<User> Users { get; set; }

        // 🔹 Projendeki diğer modeller (Solution Explorer'daki Models klasörüne göre)
        public DbSet<Artist> Artists { get; set; }
        public DbSet<Concert> Concerts { get; set; }
        public DbSet<Seat> Seats { get; set; }
        public DbSet<CartItem> CartItems { get; set; }
    }
}
