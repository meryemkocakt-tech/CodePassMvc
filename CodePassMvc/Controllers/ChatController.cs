using System;
using System.Linq;
using System.Web.Mvc;
using CodePassMvc.Models;
using System.Collections.Generic;

namespace CodePassMvc.Controllers
{
    public class ChatController : Controller
    {
        [HttpPost]
        public JsonResult SendMessage(string message)
        {
            if (string.IsNullOrWhiteSpace(message))
            {
                return Json(new
                {
                    reply = "Bir mesaj yazman gerekiyor 😊",
                    quick = GetQuickQuestions()
                });
            }

            string text = message.ToLower().Trim();
            var artists = GetAllArtists();
            string reply;

            // 1️⃣ Selamlaşma
            if (Contains(text, "merhaba", "selam", "hey", "hi"))
            {
                reply =
                    "Merhaba 👋 Ben **CodePass Bot** 🤖\n\n" +
                    "Aşağıdaki konularda yardımcı olabilirim:\n" +
                    "• Yaklaşan konserler\n" +
                    "• Sanatçı var mı?\n" +
                    "• Bilet nasıl alınır?";
            }

            // 2️⃣ Bilet almak
            else if (Contains(text, "bilet al", "bilet almak", "bilet istiyorum"))
            {
                reply =
                    "🎫 **Bilet Nasıl Alınır?**\n\n" +
                    "1️⃣ Konserler sayfasına git\n" +
                    "2️⃣ İstediğin sanatçıyı seç\n" +
                    "3️⃣ 'Bilet Al' butonuna bas\n" +
                    "4️⃣ Koltuk seç → Ödeme yap";
            }

            // 3️⃣ Konserler
            else if (Contains(text, "konser", "etkinlik", "yaklaşan"))
            {
                reply =
                    "🎶 **Yaklaşan Konserler** sayfasında tüm etkinlikleri görebilirsin.\n\n" +
                    "Sanatçı, şehir ve tarihe göre arama yapabilirsin.";
            }

            // 4️⃣ Sanatçı var mı? (EN ÖNEMLİ KISIM)
            else if (Contains(text, "var mı", "geliyor mu"))
            {
                var found = artists
                    .FirstOrDefault(a => text.Contains(a.Name.ToLower()));

                if (found != null)
                {
                    reply =
                        $"✅ **{found.Name}** konseri var 🎉\n\n" +
                        $"📍 Şehir: {found.City}\n" +
                        $"📅 Tarih: {found.Date}\n\n" +
                        $"👉 Konserler sayfasından bilet alabilirsin.";
                }
                else
                {
                    reply =
                        "😔 Aradığın sanatçı şu an listede yok.\n\n" +
                        "Ama **Konserler** sayfasını takip et, yeni konserler ekleniyor!";
                }
            }

            // 5️⃣ İletişim
            else if (Contains(text, "iletişim", "mail", "telefon", "destek"))
            {
                reply =
                    "📩 Bizimle iletişime geçmek için **İletişim** sayfasını kullanabilirsin.\n" +
                    "Her zaman yardımcı oluruz 😊";
            }

            // 6️⃣ Anlamadığında
            else
            {
                reply =
                    "🤔 Tam anlayamadım.\n\n" +
                    "Şunları deneyebilirsin:\n" +
                    "• 'Sibel Can var mı?'\n" +
                    "• 'Yaklaşan konserler'\n" +
                    "• 'Bilet almak istiyorum'";
            }

            return Json(new
            {
                reply = reply,
                quick = GetQuickQuestions()
            });
        }

        // 🔹 Tüm sanatçılar (HomeController ile AYNI)
        private List<Artist> GetAllArtists()
        {
            return new List<Artist>
            {
                new Artist { Name="Ati242", City="İstanbul", Date="25 December 2025" },
                new Artist { Name="Ayta Sözeri", City="Ankara", Date="12 January 2026" },
                new Artist { Name="Baneva", City="İzmir", Date="15 January 2026" },
                new Artist { Name="Buray", City="Bursa", Date="18 January 2026" },
                new Artist { Name="Can Bonomo", City="Eskişehir", Date="20 January 2026" },
                new Artist { Name="Candan Erçetin", City="Antalya", Date="22 January 2026" },
                new Artist { Name="Dedublüman", City="Mersin", Date="25 January 2026" },
                new Artist { Name="Derya Uluğ", City="Konya", Date="27 January 2026" },
                new Artist { Name="Drake", City="İstanbul", Date="30 January 2026" },
                new Artist { Name="Ebru Gündeş", City="Ankara", Date="1 February 2026" },
                new Artist { Name="Edis", City="İzmir", Date="3 February 2026" },
                new Artist { Name="Emir Can İğrek", City="Gaziantep", Date="5 February 2026" },
                new Artist { Name="Emre Aydın", City="Adana", Date="7 February 2026" },
                new Artist { Name="Evgeny Grinko", City="İstanbul", Date="10 February 2026" },
                new Artist { Name="Fatma Turgut", City="Ankara", Date="12 February 2026" },
                new Artist { Name="Fazıl Say", City="İzmir", Date="14 February 2026" },
                new Artist { Name="Haluk Levent", City="Antalya", Date="16 February 2026" },
                new Artist { Name="Hande Yener", City="Muğla", Date="18 February 2026" },
                new Artist { Name="Mabel Matiz", City="İstanbul", Date="20 February 2026" },
                new Artist { Name="Mahsun Kırmızıgül", City="Adana", Date="23 February 2026" },
                new Artist { Name="Megadeth", City="İstanbul", Date="25 February 2026" },
                new Artist { Name="Melike Şahin", City="Ankara", Date="27 February 2026" },
                new Artist { Name="Murat Boz", City="İzmir", Date="1 March 2026" },
                new Artist { Name="Semicenk", City="Bursa", Date="3 March 2026" },
                new Artist { Name="Sena Şener", City="Konya", Date="5 March 2026" },
                new Artist { Name="Sezen Aksu", City="Antalya", Date="7 March 2026" },
                new Artist { Name="Sibel Can", City="İstanbul", Date="10 March 2026" },
                new Artist { Name="Sıla", City="İzmir", Date="12 March 2026" },
                new Artist { Name="Simge", City="Bursa", Date="14 March 2026" },
                new Artist { Name="Şam", City="Mersin", Date="16 March 2026" },
                new Artist { Name="Şebnem Ferah", City="İstanbul", Date="18 March 2026" },
                new Artist { Name="Yıldız Tilbe", City="Ankara", Date="20 March 2026" }
            };
        }

        // 🔹 Yardımcılar
        private bool Contains(string text, params string[] keys)
        {
            return keys.Any(k => text.Contains(k));
        }

        private string[] GetQuickQuestions()
        {
            return new[]
            {
                "Yaklaşan konserler",
                "Bilet almak istiyorum",
                "Sibel Can var mı?",
                "Megadeth var mı?",
                "İletişim"
            };
        }
    }
}
