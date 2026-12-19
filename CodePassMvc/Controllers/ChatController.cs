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
                    reply = "You need to type a message 😊",
                    quick = GetQuickQuestions()
                });
            }

            string text = Normalize(message);
            var artists = GetUpcomingArtists();
            string reply;

            // GREETING
            if (IsGreeting(text))
            {
                reply =
                    "Hello 👋 I'm **CodePass Bot** 🤖\n\n" +
                    "I can help you with:\n" +
                    "• Upcoming concerts\n" +
                    "• Artist availability\n" +
                    "• How to buy tickets";
            }

            // BUY TICKET
            else if (Contains(text, "buy ticket", "ticket", "i want ticket"))
            {
                reply =
                    "🎫 **How to Buy a Ticket**\n\n" +
                    "1️⃣ Go to the Concerts page\n" +
                    "2️⃣ Select an artist\n" +
                    "3️⃣ Click the 'Buy Ticket' button\n" +
                    "4️⃣ Choose your seat → Complete payment";
            }

            // CONCERTS
            else if (Contains(text, "concert", "event", "upcoming"))
            {
                var next = artists.Take(5).ToList();
                reply = next.Count == 0
                    ? "🎶 There are no upcoming concerts right now. Check back soon!"
                    : "🎶 **Next concerts**\n\n" +
                      string.Join("\n", next.Select(a => $"• {a.Name} — {a.City}, {a.DateText}")) +
                      "\n\nSee them all on the **Concerts** page.";
            }

            // ARTIST CHECK
            else if (Contains(text, "is there", "available", "coming"))
            {
                var found = artists
                    .FirstOrDefault(a => text.Contains(Normalize(a.Name)));

                if (found != null)
                {
                    reply =
                        $"✅ **{found.Name}** concert is available 🎉\n\n" +
                        $"📍 City: {found.City}\n" +
                        $"📅 Date: {found.DateText}\n\n" +
                        $"👉 You can buy tickets from the Concerts page.";
                }
                else
                {
                    reply =
                        "😔 The artist you're looking for is not in the list right now.\n\n" +
                        "Please check the **Concerts** page for updates!";
                }
            }

            // CONTACT
            else if (Contains(text, "contact", "email", "support"))
            {
                reply =
                    "📩 You can reach us via the **Contact Us** page.\n" +
                    "We’re always happy to help 😊";
            }

            // DEFAULT
            else
            {
                reply =
                    "🤔 I didn’t quite understand that.\n\n" +
                    "Try one of these:\n" +
                    "• 'Is Sibel Can available?'\n" +
                    "• 'Upcoming concerts'\n" +
                    "• 'How can I buy a ticket?'";
            }

            return Json(new
            {
                reply = reply,
                quick = GetQuickQuestions()
            });
        }

        private List<Artist> GetUpcomingArtists()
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
        /// Türkçe "İ/I" harfleri küçültülürken farklı karakterlere dönüşebiliyor
        /// ("İğrek" -> "i̇ğrek"); karşılaştırma öncesi hepsini düz "i" yapıyoruz.
        /// </summary>
        private static string Normalize(string s)
        {
            return (s ?? "").Replace('İ', 'i').Replace('I', 'i').ToLowerInvariant().Trim();
        }

        private static bool IsGreeting(string text)
        {
            // Kelime bazında bakıyoruz; yoksa "which" gibi kelimeler "hi" sayılıyordu.
            var words = text.Split(new[] { ' ', ',', '.', '!', '?' }, StringSplitOptions.RemoveEmptyEntries);
            return words.Any(w => w == "hello" || w == "hi" || w == "hey" || w == "merhaba" || w == "selam");
        }

        private bool Contains(string text, params string[] keys)
        {
            return keys.Any(k => text.Contains(k));
        }

        private string[] GetQuickQuestions()
        {
            return new[]
            {
                "Upcoming concerts",
                "I want to buy a ticket",
                "Is Sibel Can available?",
                "Is Megadeth available?",
                "Contact"
            };
        }
    }
}
