using System;
using System.Web.Mvc;
//kkkkkkkkkkkkkkk

namespace CodePassMvc.Controllers
{
    public class ChatController : Controller
    {
        [HttpPost]
        public JsonResult SendMessage(string message)
        {
            if (string.IsNullOrWhiteSpace(message))
            {
                return Json(new { reply = "Bir şey yazmadın 😊" }, JsonRequestBehavior.AllowGet);
            }

            string text = message.ToLower();
            string reply;

            // Selamlama
            if (text.Contains("merhaba") || text.Contains("selam") || text.Contains("hey"))
            {
                reply = "Merhaba! 😊 Sana konserler, bilet satın alma, iletişim veya siteyle ilgili her konuda yardımcı olabilirim.";
            }

            // Konserler
            else if (text.Contains("konser") || text.Contains("etkinlik") || text.Contains("yaklaşan"))
            {
                reply = "Şu anda sitemizde listelenen konserlerin hepsini **Ana Sayfa → Upcoming Concerts** bölümünde bulabilirsin 🎵. Her konser kartında sanatçı, şehir, tarih ve bilet butonu bulunur.";
            }

            // Bilet fiyatı
            else if (text.Contains("bilet") && text.Contains("fiyat"))
            {
                reply = "Bilet fiyatları her etkinliğe göre değişiyor. En güncel fiyatları görmek için konser kartlarındaki **Buy Ticket** butonuna tıklayabilirsin 🎫.";
            }

            // Nasıl satın alınır
            else if (text.Contains("nasıl") && text.Contains("al"))
            {
                reply = "Bilet satın almak için konser kartındaki ‘Buy Ticket’ butonuna tıklaman yeterli 😊. Sistem seni satın alma sayfasına yönlendirecek.";
            }

            // İletişim
            else if (text.Contains("iletişim") || text.Contains("telefon") || text.Contains("mail"))
            {
                reply = "İletişim bilgilerimize **Contact** sayfasından ulaşabilirsin ☎️📩. Orada hem mail hem telefon bilgileri mevcut.";
            }

            // CodePass nedir?
            else if (text.Contains("nedir") || text.Contains("ne işe yarar"))
            {
                reply = "CodePass, Türkiye’deki konserleri ve etkinlikleri keşfetmeni sağlayan bir platformdur 🎶. Sanatçıları inceleyebilir, etkinliklere göz atabilir ve kolayca bilet satın alabilirsin.";
            }

            // Konser öner
            else if (text.Contains("öner") || text.Contains("tavsiye"))
            {
                reply = "Eğer pop seviyorsan Simge, Sıla veya Mabel Matiz öneririm 🎤. Rock seviyorsan Megadeth veya Haluk Levent iyi bir seçim olabilir 🤘. Duygusal müzik için Buray veya Melike Şahin ideal 🎧.";
            }

            // Anlamadığında
            else
            {
                reply = "Bunu tam anlayamadım 🙈. Biraz daha detaylı anlatabilir misin? Sana yardımcı olmak isterim.";
            }

            return Json(new { reply = reply }, JsonRequestBehavior.AllowGet);
        }
    }
}
