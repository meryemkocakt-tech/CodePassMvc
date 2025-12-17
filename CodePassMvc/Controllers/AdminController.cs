using System;
using System.Collections.Generic;
using System.Linq; 
using System.Web;
using System.Web.Mvc;
using CodePassMvc.Models; 

namespace CodePassMvc.Controllers
{
    public class AdminController : Controller
    {
        CodePassContext db = new CodePassContext();

        
        public ActionResult Index()
        {
            

            
            var ciro = db.Seats.Where(s => !s.IsAvailable).Sum(s => (decimal?)s.Price) ?? 0;

            
            var biletSayisi = db.Seats.Count(s => !s.IsAvailable);

            
            var konserSayisi = db.Concerts.Count();

            ViewBag.Ciro = ciro;
            ViewBag.BiletSayisi = biletSayisi;
            ViewBag.KonserSayisi = konserSayisi;

            return View();
        }

        
        public ActionResult Concerts()
        {
            var list = db.Concerts.ToList();
            return View(list);
        }

        
        [HttpGet]
        public ActionResult Create()
        {
            return View();
        }

        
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