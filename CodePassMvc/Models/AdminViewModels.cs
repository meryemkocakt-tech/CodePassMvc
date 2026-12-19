using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace CodePassMvc.Models
{
    /// <summary>Admin ana sayfasındaki istatistikler.</summary>
    public class AdminDashboardViewModel
    {
        public decimal Revenue { get; set; }
        public int SoldTickets { get; set; }
        public int TotalSeats { get; set; }
        public int OrderCount { get; set; }
        public int ConcertCount { get; set; }
        public int UpcomingConcertCount { get; set; }
        public int UserCount { get; set; }

        /// <summary>Satılan koltukların toplam koltuklara oranı (0-100).</summary>
        public int OccupancyPercent
        {
            get { return TotalSeats == 0 ? 0 : (int)Math.Round(SoldTickets * 100.0 / TotalSeats); }
        }

        public List<ArtistSalesRow> SalesByArtist { get; set; } = new List<ArtistSalesRow>();
        public List<Artist> UpcomingConcerts { get; set; } = new List<Artist>();
        public List<Order> RecentOrders { get; set; } = new List<Order>();
    }

    public class ArtistSalesRow
    {
        public string ArtistName { get; set; }
        public int Sold { get; set; }
        public int Total { get; set; }
        public decimal Revenue { get; set; }
    }

    /// <summary>Konser listesindeki bir satır: konser + satış durumu.</summary>
    public class AdminConcertRow
    {
        public Artist Artist { get; set; }
        public int Sold { get; set; }
        public int TotalSeats { get; set; }
        public bool HasOrders { get; set; }
    }

    /// <summary>Konser ekleme / düzenleme formu.</summary>
    public class ConcertFormViewModel
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Sanatçı adı zorunlu.")]
        [StringLength(100, ErrorMessage = "Sanatçı adı en fazla 100 karakter olabilir.")]
        [Display(Name = "Sanatçı")]
        public string Name { get; set; }

        [Required(ErrorMessage = "Tarih ve saat zorunlu.")]
        [Display(Name = "Tarih ve Saat")]
        public DateTime? EventDate { get; set; }

        [Required(ErrorMessage = "Şehir zorunlu.")]
        [StringLength(100, ErrorMessage = "Şehir en fazla 100 karakter olabilir.")]
        [Display(Name = "Şehir")]
        public string City { get; set; }

        [Required(ErrorMessage = "Mekan zorunlu.")]
        [StringLength(150, ErrorMessage = "Mekan en fazla 150 karakter olabilir.")]
        [Display(Name = "Mekan")]
        public string Venue { get; set; }

        [Required(ErrorMessage = "Bilet fiyatı zorunlu.")]
        [Range(1, 100000, ErrorMessage = "Fiyat 1 ile 100.000 ₺ arasında olmalı.")]
        [Display(Name = "B Blok Fiyatı (₺)")]
        public decimal? BasePrice { get; set; }

        [StringLength(500)]
        [Display(Name = "Afiş")]
        public string Image { get; set; }

        public bool IsEdit
        {
            get { return Id > 0; }
        }

        public static ConcertFormViewModel FromArtist(Artist a)
        {
            return new ConcertFormViewModel
            {
                Id = a.ArtistId,
                Name = a.Name,
                EventDate = a.EventDate,
                City = a.City,
                Venue = a.Venue,
                BasePrice = a.BasePrice,
                Image = a.Image
            };
        }

        public void ApplyTo(Artist a)
        {
            a.Name = Name.Trim();
            a.EventDate = EventDate.Value;
            a.City = City.Trim();
            a.Venue = Venue.Trim();
            a.BasePrice = BasePrice.Value;
            a.Image = string.IsNullOrWhiteSpace(Image) ? null : Image.Trim();
        }
    }
}
