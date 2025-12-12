using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CodePassMvc.Models
{
    public class Seat
    {
        [Key]
        public int SeatId { get; set; }

        [Required]
        public string SeatNumber { get; set; } = "";   // Örn: A1, A2...

        public bool IsAvailable { get; set; } = true;

        // Artist ile ilişki (istersen)
        public int ArtistId { get; set; }

        [ForeignKey("ArtistId")]
        public virtual Artist Artist { get; set; }
    }
}
