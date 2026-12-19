using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Globalization;

namespace CodePassMvc.Models
{
    /// <summary>
    /// Bir sanatçının konseri. Sitedeki tüm konser verisi bu tablodan gelir:
    /// ana sayfa, konser listesi, koltuk seçimi, admin paneli ve chatbot.
    /// </summary>
    public class Artist
    {
        public int ArtistId { get; set; }

        [Required, StringLength(100)]
        public string Name { get; set; }

        /// <summary>~/Images klasöründeki dosya adı ya da http(s) ile başlayan tam adres.</summary>
        [StringLength(500)]
        public string Image { get; set; }

        public DateTime EventDate { get; set; }

        [StringLength(100)]
        public string City { get; set; }

        [StringLength(150)]
        public string Venue { get; set; }

        /// <summary>B bloğu koltuk fiyatı. A bloğu bunun 50 ₺ fazlası.</summary>
        public decimal BasePrice { get; set; }

        public virtual List<Seat> Seats { get; set; }

        // ---- Görünümler için yardımcılar (veritabanına yazılmaz) ----

        /// <summary>Sayfalardaki JavaScript'in okuyabildiği İngilizce tarih, ör. "25 December 2026".</summary>
        [NotMapped]
        public string DateText
        {
            get { return EventDate.ToString("d MMMM yyyy", CultureInfo.GetCultureInfo("en-US")); }
        }

        [NotMapped]
        public string ImagePath
        {
            get
            {
                if (string.IsNullOrWhiteSpace(Image))
                    return "~/Images/codepass-player.png";
                if (Image.StartsWith("http://", StringComparison.OrdinalIgnoreCase) ||
                    Image.StartsWith("https://", StringComparison.OrdinalIgnoreCase))
                    return Image;
                return "~/Images/" + Image;
            }
        }

        [NotMapped]
        public bool IsPast
        {
            get { return EventDate < DateTime.Now; }
        }
    }
}
