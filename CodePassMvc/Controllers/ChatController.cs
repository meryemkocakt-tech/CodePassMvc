using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.Mvc;
using CodePassMvc.Helpers;
using CodePassMvc.Models;

namespace CodePassMvc.Controllers
{
    /// <summary>
    /// Kural tabanlı basit sohbet asistanı. Cevaplar sitenin seçili dilinde (Lang) döner,
    /// konser bilgileri veritabanından okunur. Cevaplarda **kalın** ve satır sonu kullanılabilir;
    /// sohbet penceresi bunları HTML'e çevirir.
    /// </summary>
    public class ChatController : Controller
    {
        [HttpPost]
        public JsonResult SendMessage(string message)
        {
            var text = Normalize(message);
            if (text.Length == 0)
                return Reply(Lang.T("Bir şey yazarsan yardımcı olabilirim 😊", "Type something and I'll help 😊"));

            var artists = GetUpcomingArtists();
            var mentioned = artists.FirstOrDefault(a => text.Contains(Normalize(a.Name)));

            if (mentioned != null)
            {
                return Reply(
                    Lang.T("✅ **{0}** konseri var 🎉", "✅ **{0}** is playing 🎉").Replace("{0}", mentioned.Name) + "\n\n" +
                    "📍 " + mentioned.Venue + ", " + mentioned.City + "\n" +
                    "📅 " + Lang.DateTimeLong(mentioned.EventDate) + "\n" +
                    "🎟️ " + Lang.T("Biletler ", "Tickets from ") + Lang.Money(mentioned.BasePrice) + Lang.T("’den başlıyor.", "."));
            }

            if (HasWord(text, "merhaba", "selam", "hello", "hi", "hey"))
            {
                return Reply(Lang.T(
                    "Merhaba 👋 Ben **CodePass Bot**.\n\nŞunlarda yardımcı olabilirim:\n• Yaklaşan konserler\n• Bir sanatçının konseri var mı\n• Bilet nasıl alınır",
                    "Hi 👋 I'm **CodePass Bot**.\n\nI can help with:\n• Upcoming concerts\n• Whether an artist is playing\n• How to buy tickets"));
            }

            if (HasAny(text, "bilet", "ticket", "satin al", "nasil al", "buy"))
            {
                return Reply(Lang.T(
                    "🎫 **Bilet nasıl alınır?**\n\n1. Konserler sayfasından bir konser seç\n2. Koltuk seç ve sepete ekle\n3. Giriş yap ve ödemeyi tamamla\n4. Biletin **Biletlerim** sayfasında QR koduyla hazır",
                    "🎫 **How to buy a ticket**\n\n1. Pick a concert on the Concerts page\n2. Choose your seats\n3. Log in and complete payment\n4. Your QR ticket is ready under **My tickets**"));
            }

            if (HasAny(text, "konser", "concert", "etkinlik", "event", "yaklasan", "upcoming"))
            {
                var next = artists.Take(5).ToList();
                if (next.Count == 0)
                    return Reply(Lang.T("🎶 Şu an yaklaşan konser yok. Yakında tekrar bak!", "🎶 No upcoming concerts right now. Check back soon!"));

                return Reply(
                    Lang.T("🎶 **Sıradaki konserler**\n\n", "🎶 **Next concerts**\n\n") +
                    string.Join("\n", next.Select(a => "• " + a.Name + " — " + a.City + ", " + Lang.Date(a.EventDate))) +
                    Lang.T("\n\nHepsi **Konserler** sayfasında.", "\n\nSee them all on the **Concerts** page."));
            }

            if (HasAny(text, "var mi", "available", "coming", "gelecek mi", "is there"))
            {
                return Reply(Lang.T(
                    "😔 Aradığın sanatçının yaklaşan bir konseri görünmüyor. **Konserler** sayfasına göz atabilirsin.",
                    "😔 I couldn't find an upcoming concert for that artist. Have a look at the **Concerts** page."));
            }

            if (HasAny(text, "iletisim", "contact", "destek", "support", "mail"))
            {
                return Reply(Lang.T(
                    "📩 Bize **İletişim** sayfasından ulaşabilirsin. Yardım etmekten mutluluk duyarız 😊",
                    "📩 You can reach us from the **Contact** page. We're happy to help 😊"));
            }

            return Reply(Lang.T(
                "🤔 Tam anlayamadım. Şunlardan birini deneyebilirsin:\n• \"Sezen Aksu konseri var mı?\"\n• \"Yaklaşan konserler\"\n• \"Nasıl bilet alırım?\"",
                "🤔 I didn't quite get that. Try one of these:\n• \"Is Sezen Aksu playing?\"\n• \"Upcoming concerts\"\n• \"How do I buy a ticket?\""));
        }

        private JsonResult Reply(string reply)
        {
            return Json(new { reply, quick = QuickQuestions() });
        }

        private static string[] QuickQuestions()
        {
            return Lang.IsEnglish
                ? new[] { "Upcoming concerts", "How do I buy a ticket?", "Is Sezen Aksu playing?", "Contact" }
                : new[] { "Yaklaşan konserler", "Nasıl bilet alırım?", "Sezen Aksu konseri var mı?", "İletişim" };
        }

        private static List<Artist> GetUpcomingArtists()
        {
            var now = DateTime.Now;
            using (var db = new CodePassContext())
            {
                return db.Artists
                    .Where(a => a.EventDate >= now)
                    .OrderBy(a => a.EventDate)
                    .ToList();
            }
        }

        /// <summary>
        /// Küçük harfe çevirip Türkçe karakterleri sadeleştirir ("İğrek" -> "igrek", "satın" -> "satin"),
        /// böylece kullanıcı Türkçe karakter kullansa da kullanmasa da eşleşir.
        /// </summary>
        private static string Normalize(string s)
        {
            var lower = (s ?? "").Replace('İ', 'i').Replace('I', 'i').ToLowerInvariant().Trim();
            return lower
                .Replace('ı', 'i').Replace('ğ', 'g').Replace('ü', 'u')
                .Replace('ş', 's').Replace('ö', 'o').Replace('ç', 'c')
                .Replace("\u0307", "");
        }

        private static bool HasAny(string text, params string[] keys)
        {
            return keys.Any(text.Contains);
        }

        private static bool HasWord(string text, params string[] words)
        {
            var parts = text.Split(new[] { ' ', ',', '.', '!', '?' }, StringSplitOptions.RemoveEmptyEntries);
            return parts.Any(words.Contains);
        }
    }
}
