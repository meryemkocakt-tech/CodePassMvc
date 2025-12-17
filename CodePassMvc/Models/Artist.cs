using System.Collections.Generic;

namespace CodePassMvc.Models
{
    public class Artist
    {
        public int ArtistId { get; set; }
        public string Name { get; set; }
        public string Image { get; set; }
        public string Date { get; set; }
        public string City { get; set; }

        public string Venue { get; set; }   // 👈 BU SATIR VAR OLMAK ZORUNDA

        public int VenueId { get; set; }
        public decimal BasePrice { get; set; }
        public virtual List<Seat> Seats { get; set; }
    }
}
