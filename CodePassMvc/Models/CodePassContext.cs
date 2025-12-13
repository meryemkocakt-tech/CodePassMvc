using System.Collections.Generic;
using System.Data.Entity;

namespace CodePassMvc.Models
{
    public class CodePassDbContext : DbContext
    {
        public CodePassDbContext()
            : base("CodePassDb")  
        {
        }

        public DbSet<Artist> Artists { get; set; }
        public DbSet<Seat> Seats { get; set; }
        public DbSet<CartItem> CartItems { get; set; }
    }
}

