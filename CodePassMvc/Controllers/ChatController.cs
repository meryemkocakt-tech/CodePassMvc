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

            string text = message.ToLower().Trim();
            var artists = GetAllArtists();
            string reply;

            // GREETING
            if (Contains(text, "hello", "hi", "hey"))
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
                reply =
                    "🎶 You can see all events on the **Upcoming Concerts** page.\n\n" +
                    "You can search by artist, city or date.";
            }

            // ARTIST CHECK
            else if (Contains(text, "is there", "available", "coming"))
            {
                var found = artists
                    .FirstOrDefault(a => text.Contains(a.Name.ToLower()));

                if (found != null)
                {
                    reply =
                        $"✅ **{found.Name}** concert is available 🎉\n\n" +
                        $"📍 City: {found.City}\n" +
                        $"📅 Date: {found.Date}\n\n" +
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

        // ARTIST DATA
        private List<Artist> GetAllArtists()
        {
            return new List<Artist>
            {
                new Artist { Name="Ati242", City="Istanbul", Date="25 December 2025" },
                new Artist { Name="Ayta Sözeri", City="Ankara", Date="12 January 2026" },
                new Artist { Name="Baneva", City="Izmir", Date="15 January 2026" },
                new Artist { Name="Buray", City="Bursa", Date="18 January 2026" },
                new Artist { Name="Can Bonomo", City="Eskisehir", Date="20 January 2026" },
                new Artist { Name="Candan Erçetin", City="Antalya", Date="22 January 2026" },
                new Artist { Name="Dedublüman", City="Mersin", Date="25 January 2026" },
                new Artist { Name="Derya Uluğ", City="Konya", Date="27 January 2026" },
                new Artist { Name="Drake", City="Istanbul", Date="30 January 2026" },
                new Artist { Name="Ebru Gündeş", City="Ankara", Date="1 February 2026" },
                new Artist { Name="Edis", City="Izmir", Date="3 February 2026" },
                new Artist { Name="Emir Can İğrek", City="Gaziantep", Date="5 February 2026" },
                new Artist { Name="Emre Aydın", City="Adana", Date="7 February 2026" },
                new Artist { Name="Evgeny Grinko", City="Istanbul", Date="10 February 2026" },
                new Artist { Name="Fatma Turgut", City="Ankara", Date="12 February 2026" },
                new Artist { Name="Fazıl Say", City="Izmir", Date="14 February 2026" },
                new Artist { Name="Haluk Levent", City="Antalya", Date="16 February 2026" },
                new Artist { Name="Hande Yener", City="Mugla", Date="18 February 2026" },
                new Artist { Name="Mabel Matiz", City="Istanbul", Date="20 February 2026" },
                new Artist { Name="Mahsun Kırmızıgül", City="Adana", Date="23 February 2026" },
                new Artist { Name="Megadeth", City="Istanbul", Date="25 February 2026" },
                new Artist { Name="Melike Şahin", City="Ankara", Date="27 February 2026" },
                new Artist { Name="Murat Boz", City="Izmir", Date="1 March 2026" },
                new Artist { Name="Semicenk", City="Bursa", Date="3 March 2026" },
                new Artist { Name="Sena Şener", City="Konya", Date="5 March 2026" },
                new Artist { Name="Sezen Aksu", City="Antalya", Date="7 March 2026" },
                new Artist { Name="Sibel Can", City="Istanbul", Date="10 March 2026" },
                new Artist { Name="Sıla", City="Izmir", Date="12 March 2026" },
                new Artist { Name="Simge", City="Bursa", Date="14 March 2026" },
                new Artist { Name="Şam", City="Mersin", Date="16 March 2026" },
                new Artist { Name="Şebnem Ferah", City="Istanbul", Date="18 March 2026" },
                new Artist { Name="Yıldız Tilbe", City="Ankara", Date="20 March 2026" }
            };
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
