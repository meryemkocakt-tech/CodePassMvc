using System.Data.Entity;

namespace CodePassMvc.Models
{
    public class CodePassContext : DbContext
    {
        // "DefaultConnection" Web.config'teki bağlantı dizesinin adı.
        public CodePassContext() : base("name=DefaultConnection")
        {
        }

        public DbSet<User> Users { get; set; }
        public DbSet<Artist> Artists { get; set; }
        public DbSet<Seat> Seats { get; set; }
        public DbSet<Order> Orders { get; set; }
        public DbSet<OrderItem> OrderItems { get; set; }

        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {
            // Satışı olan bir konser silinirse siparişler de silinmesin.
            modelBuilder.Entity<Order>()
                .HasRequired(o => o.Artist)
                .WithMany()
                .HasForeignKey(o => o.ArtistId)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<Order>()
                .HasIndex(o => o.Code)
                .IsUnique();

            base.OnModelCreating(modelBuilder);
        }
    }
}
