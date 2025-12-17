using System;
using System.Linq;
using System.Web.Mvc;
using CodePassMvc.Models;

namespace CodePassMvc.Controllers
{
    public class ChatController : Controller
    {
        [HttpPost]
        public JsonResult SendMessage(string message)
        {
            if (string.IsNullOrWhiteSpace(message))
            {
                return Json(new { reply = "Bir mesaj yazman gerekiyor 😊" });
            }

            string text = message.ToLower().Trim();
            string reply;

            // 🔹 Selamlaşma
            if (ContainsAny(text, "merhaba", "selam", "hey", "hi"))
            {
                reply = "Merhaba 👋 Ben CodePass Bot 🤖\n" +
                        "• Yaklaşan konserleri gösterebilirim\n" +
                        "• Bilet satın alma konusunda yardımcı olurum\n" +
                        "• Sanatçı var mı diye kontrol edebilirim";
            }

            // 🔹 Bilet almak istiyorum
            else if (ContainsAny(text, "bilet almak", "bilet al", "bilet istiyorum"))
            {
                reply = "🎫 Bilet almak için:\n" +
                        "1️⃣ Ana Sayfa veya Konserler sayfasına git\n" +
                        "2️⃣ İlgilendiğin konseri seç\n" +
                        "3️⃣ 'Bilet Al' butonuna tıkla\n" +
                        "4️⃣ Koltuk seçimini yap ve ödeme adımına geç";
            }

            // 🔹 Konser soruları
            else if (ContainsAny(text, "konser", "etkinlik", "yaklaşan"))
            {
                reply = "🎶 Yaklaşan tüm konserleri **Konserler** sayfasında görebilirsin.\n" +
                        "Sanatçı, şehir ve tarihe göre filtreleme yapabilirsin.";
            }

            // 🔹 Belirli sanatçı var mı?
            else if (ContainsAny(text, "var mı", "geliyor mu"))
            {
                var artists = GetArtists();
                var found = artists.FirstOrDefault(a => text.Contains(a.Name.ToLower()));

                if (found != null)
                {
                    reply = $"✅ Evet! **{found.Name}** konseri var 🎉\n" +
                            $"📍 Şehir: {found.City}\n" +
                            $"📅 Tarih: {found.Date}\n" +
                            $"👉 Konserler sayfasından bilet alabilirsin.";
                }
                else
                {
                    reply = "😔 Aradığın sanatçı şu an listede yok.\n" +
                            "Ama Konserler sayfasını takip et, yeni konserler ekleniyor!";
                }
            }

            // 🔹 İletişim
            else if (ContainsAny(text, "iletişim", "telefon", "mail", "destek"))
            {
                reply = "📩 Bizimle iletişime geçmek için **İletişim** sayfasını kullanabilirsin.\n" +
                        "Her türlü sorunda yardımcı oluruz 😊";
            }

            // 🔹 Anlamadığında
            else
            {
                reply = "🤔 Tam olarak anlayamadım.\n" +
                        "Şunları deneyebilirsin:\n" +
                        "• 'Bilet almak istiyorum'\n" +
                        "• 'Megadeth var mı?'\n" +
                        "• 'Yaklaşan konserler'";
            }

            return Json(new { reply = reply });
        }

        // 🔧 Yardımcı: kelime kontrolü
        private bool ContainsAny(string text, params string[] words)
        {
            return words.Any(w => text.Contains(w));
        }

        // 🔧 Sanatçı listesi (HomeController ile uyumlu)
        private Artist[] GetArtists()
        {
            return new[]
            {
                new Artist { Name = "Megadeth", City = "İstanbul", Date = "25 February 2026" },
                new Artist { Name = "Mabel Matiz", City = "İstanbul", Date = "20 February 2026" },
                new Artist { Name = "Simge", City = "Bursa", Date = "14 March 2026" },
                new Artist { Name = "Sıla", City = "İzmir", Date = "12 March 2026" }
            };
        }
    }
}
