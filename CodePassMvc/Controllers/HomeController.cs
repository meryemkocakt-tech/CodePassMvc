using CodePassMvc.Models;
using System.Collections.Generic;
using System.Linq;
using System.Web.Mvc;

namespace CodePassMvc.Controllers
{
    public class HomeController : Controller
    {
        public ActionResult Index()
        {
            var artists = GetArtists();
            return View(artists);
        }

        // ⭐ ARAMA METODU (DÜZELTİLMİŞ SÜRÜM)
        public ActionResult Search(string query)
        {
            var artists = GetArtists();

            // ❗ query boşsa hata olmaması için kontrol
            if (string.IsNullOrWhiteSpace(query))
            {
                return View("Index", artists);
            }

            var results = artists
                .Where(a => a.Name.ToLower().Contains(query.ToLower()))
                .ToList();

            return View("Index", results);
        }

        // ⭐ TÜM SANATÇILARI GETİREN METOT
        private List<Artist> GetArtists()
        {
            return new List<Artist>
            {
                new Artist { Name = "Ati242", Image = "Ati242.jpg", Date = "25 Aralık 2025", City = "İstanbul" },
                new Artist { Name = "Ayta Sözeri", Image = "Ayta Sözeri.jpg", Date = "12 Ocak 2026", City = "Ankara" },
                new Artist { Name = "Baneva", Image = "Baneva.jpg", Date = "15 Ocak 2026", City = "İzmir" },
                new Artist { Name = "Buray", Image = "Buray.jpg", Date = "18 Ocak 2026", City = "Bursa" },
                new Artist { Name = "Can Bonomo", Image = "Can Bonomo.jpg", Date = "20 Ocak 2026", City = "Eskişehir" },
                new Artist { Name = "Candan Erçetin", Image = "Candan Erçetin.jpg", Date = "22 Ocak 2026", City = "Antalya" },
                new Artist { Name = "Dedublüman", Image = "Dedublüman.jpg", Date = "25 Ocak 2026", City = "Mersin" },
                new Artist { Name = "Derya Uluğ", Image = "Derya Uluğ.jpg", Date = "27 Ocak 2026", City = "Konya" },
                new Artist { Name = "Drake", Image = "Drake.jpg", Date = "30 Ocak 2026", City = "İstanbul" },
                new Artist { Name = "Ebru Gündeş", Image = "Ebru Gündeş.jpg", Date = "1 Şubat 2026", City = "Ankara" },
                new Artist { Name = "Edis", Image = "Edis.jpg", Date = "3 Şubat 2026", City = "İzmir" },
                new Artist { Name = "Emir Can İğrek", Image = "Emir Can İğrek.jpg", Date = "5 Şubat 2026", City = "Gaziantep" },
                new Artist { Name = "Emre Aydın", Image = "Emre Aydın.jpg", Date = "7 Şubat 2026", City = "Adana" },
                new Artist { Name = "Evgeny Grinko", Image = "Evgeny Grinko.jpg", Date = "10 Şubat 2026", City = "İstanbul" },
                new Artist { Name = "Fatma Turgut", Image = "Fatma Turgut.jpg", Date = "12 Şubat 2026", City = "Ankara" },
                new Artist { Name = "Fazıl Say", Image = "Fazıl Say.jpg", Date = "14 Şubat 2026", City = "İzmir" },
                new Artist { Name = "Haluk Levent", Image = "Haluk Levent.jpg", Date = "16 Şubat 2026", City = "Antalya" },
                new Artist { Name = "Hande Yener", Image = "Hande Yener.jpg", Date = "18 Şubat 2026", City = "Muğla" },
                new Artist { Name = "Mabel Matiz", Image = "mabel matiz.jpg", Date = "20 Şubat 2026", City = "İstanbul" },
                new Artist { Name = "Mahsun Kırmızıgül", Image = "Mahsun Kırmızıgül.jpg", Date = "23 Şubat 2026", City = "Adana" },
                new Artist { Name = "Megadeth", Image = "Megadeth.jpg", Date = "25 Şubat 2026", City = "İstanbul" },
                new Artist { Name = "Melike Şahin", Image = "Melike Şahin.jpg", Date = "27 Şubat 2026", City = "Ankara" },
                new Artist { Name = "Murat Boz", Image = "Murat Boz.jpg", Date = "1 Mart 2026", City = "İzmir" },
                new Artist { Name = "Semicenk", Image = "Semicenk.jpg", Date = "3 Mart 2026", City = "Bursa" },
                new Artist { Name = "Sena Şener", Image = "Sena Şener.jpg", Date = "5 Mart 2026", City = "Konya" },
                new Artist { Name = "Sezen Aksu", Image = "Sezen Aksu.jpg", Date = "7 Mart 2026", City = "Antalya" },
                new Artist { Name = "Sibel Can", Image = "Sibel Can.jpg", Date = "10 Mart 2026", City = "İstanbul" },
                new Artist { Name = "Sıla", Image = "Sıla.jpg", Date = "12 Mart 2026", City = "İzmir" },
                new Artist { Name = "Simge", Image = "Simge.jpg", Date = "14 Mart 2026", City = "Bursa" },
                new Artist { Name = "Şam", Image = "Şam.jpg", Date = "16 Mart 2026", City = "Mersin" },
                new Artist { Name = "Şebnem Ferah", Image = "Şebnem Ferah.jpg", Date = "18 Mart 2026", City = "İstanbul" },
                new Artist { Name = "Yıldız Tilbe", Image = "Yıldız Tilbe.jpg", Date = "20 Mart 2026", City = "Ankara" }
            };
        }

        public ActionResult About()
        {
            ViewBag.Message = "CodePass is a concert discovery platform.";
            return View();
        }

        public ActionResult Contact()
        {
            ViewBag.Message = "Contact us!";
            return View();
        }
        public ActionResult Concerts()
        {
            return View();
        }

    }
}
