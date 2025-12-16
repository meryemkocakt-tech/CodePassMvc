using System;
using System.ComponentModel.DataAnnotations;

namespace CodePassMvc.Models
{
    public class Concert
    {
        [Key]
        public int Id { get; set; }

        [Display(Name = "Sanatçı")]
        public string ArtistName { get; set; }

        [Display(Name = "Konser Adı")]
        public string ConcertName { get; set; }

        // --- YENİ EKLENEN ÖZELLİKLER ---

        [Display(Name = "Tarih ve Saat")]
        public DateTime Date { get; set; } // Konser ne zaman?

        [Display(Name = "Konum")]
        public string Location { get; set; } // Nerede?

        [Display(Name = "Afiş Resmi (URL)")]
        public string ImageUrl { get; set; } // Görsel linki
    }
}