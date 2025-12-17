using CodePassMvc.Models;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace CodePassMvc.Controllers
{
    public class HomeController : Controller
    {
        public ActionResult Index(string search)
        {
            var artists = GetArtists();

            if (!string.IsNullOrEmpty(search))
            {
                artists = artists
                    .Where(a => a.Name.ToLower().Contains(search.ToLower()))
                    .ToList();
            }

            return View(artists);
        }


        
        public ActionResult Search(string query)
        {
            var artists = GetArtists();

            if (string.IsNullOrWhiteSpace(query))
            {
                return View("Index", artists);
            }

            var results = artists
                .Where(a => (a.Name ?? "").ToLower().Contains(query.ToLower()))
                .ToList();

            return View("Index", results);
        }

        public ActionResult Concerts(string q, string sort = "upcoming")
        {
            var concerts = GetArtists();

         
            if (!string.IsNullOrWhiteSpace(q))
            {
                string query = q.Trim().ToLower();
                concerts = concerts
                    .Where(a =>
                        (a.Name ?? "").ToLower().Contains(query) ||
                        (a.City ?? "").ToLower().Contains(query) ||
                        (a.Date ?? "").ToLower().Contains(query))
                    .ToList();
            }

           
            switch ((sort ?? "").ToLower())
            {
                case "az":
                    concerts = concerts.OrderBy(a => a.Name).ToList();
                    break;

                case "za":
                    concerts = concerts.OrderByDescending(a => a.Name).ToList();
                    break;

                default: 
                    concerts = concerts.OrderBy(a => ParseTrDate(a.Date)).ToList();
                    break;
            }

            ViewBag.Sort = sort;
            ViewBag.Query = q;

            return View(concerts); 
        }

        
        private DateTime ParseTrDate(string dateText)
        {
            var culture = new CultureInfo("tr-TR");

            if (DateTime.TryParse(dateText, culture, DateTimeStyles.None, out var dt))
                return dt;

            return DateTime.MaxValue;
        }

        
        private List<Artist> GetArtists()
        {
            return new List<Artist>
            {
               new Artist { ArtistId = 1,  Name="Ati242", Image="Ati242.jpg", Date="25 December 2025", City="İstanbul", Venue="Harbiye Açıkhava Tiyatrosu" },
new Artist { ArtistId = 2,  Name="Ayta Sözeri", Image="Ayta.jpeg", Date="12 January 2026", City="Ankara", Venue="Ankara Arena" },
new Artist { ArtistId = 3,  Name="Baneva", Image="Baneva.jpg", Date="15 January 2026", City="İzmir", Venue="Kültürpark Açıkhava" },
new Artist { ArtistId = 4,  Name="Buray", Image="Buray.jpg", Date="18 January 2026", City="Bursa", Venue="Merinos Atatürk Kongre Kültür Merkezi" },

new Artist { ArtistId = 5,  Name="Can Bonomo", Image="Can Bonomo.jpg", Date="20 January 2026", City="Eskişehir", Venue="Vehbi Koç Kongre Merkezi" },
new Artist { ArtistId = 6,  Name="Candan Erçetin", Image="Candan Erçetin.jpg", Date="22 January 2026", City="Antalya", Venue="Konyaaltı Açıkhava Tiyatrosu" },
new Artist { ArtistId = 7,  Name="Dedublüman", Image="Dedublüman.jpg", Date="25 January 2026", City="Mersin", Venue="Mersin Kültür Merkezi" },
new Artist { ArtistId = 8,  Name="Derya Uluğ", Image="Derya Uluğ.jpg", Date="27 January 2026", City="Konya", Venue="Selçuklu Kongre Merkezi" },

new Artist { ArtistId = 9,  Name="Drake", Image="Drake.jpg", Date="30 January 2026", City="İstanbul", Venue="Volkswagen Arena" },
new Artist { ArtistId = 10, Name="Ebru Gündeş", Image="Ebru Gündeş.jpg", Date="1 February 2026", City="Ankara", Venue="Congresium Ankara" },
new Artist { ArtistId = 11, Name="Edis", Image="Edis.jpeg", Date="3 February 2026", City="İzmir", Venue="İsmet İnönü Sanat Merkezi" },
new Artist { ArtistId = 12, Name="Emir Can İğrek", Image="Emir Can İğrek.jpg", Date="5 February 2026", City="Gaziantep", Venue="GAÜN Mavera Kongre Merkezi" },

new Artist { ArtistId = 13, Name="Emre Aydın", Image="Emre Aydın.jpg", Date="7 February 2026", City="Adana", Venue="Çukurova Üniversitesi Amfi Tiyatro" },
new Artist { ArtistId = 14, Name="Evgeny Grinko", Image="Evgeny Grinko.jpg", Date="10 February 2026", City="İstanbul", Venue="Zorlu PSM Turkcell Sahnesi" },
new Artist { ArtistId = 15, Name="Fatma Turgut", Image="Fatma Turgut.jpg", Date="12 February 2026", City="Ankara", Venue="Atatürk Kültür Merkezi" },
new Artist { ArtistId = 16, Name="Fazıl Say", Image="Fazıl Say.jpg", Date="14 February 2026", City="İzmir", Venue="Ahmed Adnan Saygun Sanat Merkezi" },

new Artist { ArtistId = 17, Name="Haluk Levent", Image="haluk.jpg", Date="16 February 2026", City="Antalya", Venue="ASAT Açıkhava Sahnesi" },
new Artist { ArtistId = 18, Name="Hande Yener", Image="Hande Yener.jpg", Date="18 February 2026", City="Muğla", Venue="Muğla Büyükşehir Kültür Merkezi" },
new Artist { ArtistId = 19, Name="Mabel Matiz", Image="mabel matiz.jpg", Date="20 February 2026", City="İstanbul", Venue="Kuruçeşme Açıkhava" },
new Artist { ArtistId = 20, Name="Mahsun Kırmızıgül", Image="Mahsun Kırmızıgül.jpg", Date="23 February 2026", City="Adana", Venue="Adana Kültür Yolu Açıkhava" },

new Artist { ArtistId = 21, Name="Megadeth", Image="Megadeth.jpg", Date="25 February 2026", City="İstanbul", Venue="Parkorman" },
new Artist { ArtistId = 22, Name="Melike Şahin", Image="Melike Şahin.jpg", Date="27 February 2026", City="Ankara", Venue="ODTÜ Vişnelik" },
new Artist { ArtistId = 23, Name="Murat Boz", Image="Murat Boz.jpg", Date="1 March 2026", City="İzmir", Venue="Halkapınar Spor Salonu" },
new Artist { ArtistId = 24, Name="Semicenk", Image="Semicenk.jpg", Date="3 March 2026", City="Bursa", Venue="Atatürk Kongre ve Kültür Merkezi" },

new Artist { ArtistId = 25, Name="Sena Şener", Image="Sena Şener.jpg", Date="5 March 2026", City="Konya", Venue="Selçuklu Kongre Merkezi" },
new Artist { ArtistId = 26, Name="Sezen Aksu", Image="Sezen Aksu.jpg", Date="7 March 2026", City="Antalya", Venue="Cam Piramit Kongre Merkezi" },
new Artist { ArtistId = 27, Name="Sibel Can", Image="Sibel Can.jpg", Date="10 March 2026", City="İstanbul", Venue="Tim Show Center" },
new Artist { ArtistId = 28, Name="Sıla", Image="Sıla.jpg", Date="12 March 2026", City="İzmir", Venue="Bostanlı Suat Taşer Tiyatrosu" },

new Artist { ArtistId = 29, Name="Simge", Image="Simge.jpg", Date="14 March 2026", City="Bursa", Venue="BAOB Fuar Alanı" },
new Artist { ArtistId = 30, Name="Şam", Image="Şam.jpg", Date="16 March 2026", City="Mersin", Venue="Yenişehir Atatürk Kültür Merkezi" },
new Artist { ArtistId = 31, Name="Şebnem Ferah", Image="Şebnem Ferah.jpg", Date="18 March 2026", City="İstanbul", Venue="Volkswagen Arena" },
new Artist { ArtistId = 32, Name="Yıldız Tilbe", Image="Yıldız Tilbe.jpg", Date="20 March 2026", City="Ankara", Venue="CSO Ada Ankara" }


            };
        }

 
        public ActionResult About()
        {
            ViewBag.Message = "CodePass is a concert discovery platform.";
            return View();
        }

        public ActionResult ConcertDetail(int id)
        {
            var artist = GetArtists().FirstOrDefault(a => a.ArtistId == id);

            if (artist == null)
                return HttpNotFound();

            
            ViewBag.OtherEvents = GetArtists()
                .Where(x => x.Venue == artist.Venue && x.ArtistId != artist.ArtistId)
                .Take(6)
                .ToList();

            return View(artist); 
        }

        public ActionResult Contact()
        {
            ViewBag.Message = "Contact us!";
            return View();
        }
    }
}
