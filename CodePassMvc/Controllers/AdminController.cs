using System;
using System.Collections.Generic;
using System.Linq; // Sum, Count, Where komutları için şart
using System.Web;
using System.Web.Mvc;
using CodePassMvc.Models; // Modelleri (Concert, Seat) tanısın diye

namespace CodePassMvc.Controllers
{
    public class AdminController : Controller
    {
        CodePassContext db = new CodePassContext();

        // --- 1. PANEL ANA SAYFASI (DASHBOARD) ---
        public ActionResult Index()
        {
            // DÜZELTME YAPILDI: Senin sisteminde koltuklar "IsAvailable" (Boş mu?) diye tutuluyor.
            // Satılan biletleri bulmak için "Boş Değilse" (!s.IsAvailable) dememiz lazım.

            // 1. Ciro: Boş olmayan (satılmış) koltukların fiyatlarını topla
            var ciro = db.Seats.Where(s => !s.IsAvailable).Sum(s => (decimal?)s.Price) ?? 0;

            // 2. Satılan Bilet: Boş olmayan koltukları say
            var biletSayisi = db.Seats.Count(s => !s.IsAvailable);

            // 3. Konser Sayısı
            var konserSayisi = db.Concerts.Count();

            ViewBag.Ciro = ciro;
            ViewBag.BiletSayisi = biletSayisi;
            ViewBag.KonserSayisi = konserSayisi;

            return View();
        }

        // --- 2. KONSERLERİ LİSTELE ---
        public ActionResult Concerts()
        {
            var list = db.Concerts.ToList();
            return View(list);
        }

        // --- 3. YENİ KONSER EKLE (FORMU GÖSTER) ---
        [HttpGet]
        public ActionResult Create()
        {
            return View();
        }

        // --- 4. YENİ KONSER EKLE (KAYDET) ---
        [HttpPost]
        public ActionResult Create(Concert model)
        {
            if (ModelState.IsValid)
            {
                db.Concerts.Add(model);
                db.SaveChanges();
                return RedirectToAction("Concerts");
            }
            return View(model);
        }

        // --- 5. KONSER SİL ---
        public ActionResult Delete(int id)
        {
            var silinecek = db.Concerts.Find(id);
            if (silinecek != null)
            {
                db.Concerts.Remove(silinecek);
                db.SaveChanges();
            }
            return RedirectToAction("Concerts");
        }
    }
}