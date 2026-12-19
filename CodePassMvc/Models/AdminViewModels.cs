using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace CodePassMvc.Models
{
    /// <summary>
    /// Admin ana sayfasındaki istatistikler.
    /// </summary>
    public class AdminDashboardViewModel
    {
        public decimal Revenue { get; set; }
        public int SoldTickets { get; set; }
        public int TotalSeats { get; set; }
        public int ConcertCount { get; set; }
        public int UpcomingConcertCount { get; set; }
        public int UserCount { get; set; }

        /// <summary>Satılan koltukların toplam koltuklara oranı (0-100).</summary>
        public int OccupancyPercent
        {
            get { return TotalSeats == 0 ? 0 : (int)Math.Round(SoldTickets * 100.0 / TotalSeats); }
        }

        public List<ArtistSalesRow> SalesByArtist { get; set; } = new List<ArtistSalesRow>();
        public List<Concert> UpcomingConcerts { get; set; } = new List<Concert>();
    }

    public class ArtistSalesRow
    {
        public string ArtistName { get; set; }
        public int Sold { get; set; }
        public int Total { get; set; }
        public decimal Revenue { get; set; }
    }

    /// <summary>
    /// Konser ekleme / düzenleme formu.
    /// Doğrulama kuralları burada tutuluyor; Concert entity'sine eklenseydi
    /// veritabanı şeması değişir ve yeni migration gerekirdi.
    /// </summary>
    public class ConcertFormViewModel
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Sanatçı adı zorunlu.")]
        [StringLength(100, ErrorMessage = "Sanatçı adı en fazla 100 karakter olabilir.")]
        [Display(Name = "Sanatçı")]
        public string ArtistName { get; set; }

        [Required(ErrorMessage = "Konser adı zorunlu.")]
        [StringLength(150, ErrorMessage = "Konser adı en fazla 150 karakter olabilir.")]
        [Display(Name = "Konser Adı")]
        public string ConcertName { get; set; }

        [Required(ErrorMessage = "Tarih ve saat zorunlu.")]
        [Display(Name = "Tarih ve Saat")]
        public DateTime? Date { get; set; }

        [Required(ErrorMessage = "Konum zorunlu.")]
        [StringLength(150, ErrorMessage = "Konum en fazla 150 karakter olabilir.")]
        [Display(Name = "Konum")]
        public string Location { get; set; }

        [Url(ErrorMessage = "Geçerli bir resim adresi girin (http:// veya https:// ile başlamalı).")]
        [Display(Name = "Afiş Resmi (URL)")]
        public string ImageUrl { get; set; }

        public bool IsEdit
        {
            get { return Id > 0; }
        }

        public static ConcertFormViewModel FromConcert(Concert c)
        {
            return new ConcertFormViewModel
            {
                Id = c.Id,
                ArtistName = c.ArtistName,
                ConcertName = c.ConcertName,
                Date = c.Date,
                Location = c.Location,
                ImageUrl = c.ImageUrl
            };
        }

        public void ApplyTo(Concert c)
        {
            c.ArtistName = ArtistName.Trim();
            c.ConcertName = ConcertName.Trim();
            c.Date = Date.Value;
            c.Location = Location.Trim();
            c.ImageUrl = string.IsNullOrWhiteSpace(ImageUrl) ? null : ImageUrl.Trim();
        }
    }
}
