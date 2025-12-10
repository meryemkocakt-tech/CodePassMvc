using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace CodePassMvc.Models
{
    public class Artist
    {
        public string Name { get; set; }        // Değiştirilmedi
        public string Image { get; set; }       // Değiştirilmedi
        public string Date { get; set; }        // Değiştirilmedi
        public string City { get; set; }        // Değiştirilmedi

        // --- EKLENEN KISIMLAR ---

        public int ArtistId { get; set; }       // Her konser için ID
        public int VenueId { get; set; }        // Mekan ID (Harbiye)
        public decimal BasePrice { get; set; }  // Bilet taban fiyatı

        // Her sanatçıya ait koltuk listesi (koltuk seçimi için)
        public virtual List<Seat> Seats { get; set; }
    }
}
