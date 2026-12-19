﻿using System;
using System.Linq;
using System.Web.Mvc;
using CodePassMvc.Filters;
using CodePassMvc.Models;

namespace CodePassMvc.Controllers
{
    [AdminOnly]
    public class AdminController : Controller
    {
        private readonly CodePassContext db = new CodePassContext();

        // GET: /Admin
        public ActionResult Index()
        {
            var now = DateTime.Now;

            var salesByArtist = db.Seats
                .GroupBy(s => s.ArtistId)
                .Select(g => new
                {
                    ArtistId = g.Key,
                    Sold = g.Count(s => !s.IsAvailable),
                    Total = g.Count(),
                    Revenue = g.Where(s => !s.IsAvailable).Sum(s => (decimal?)s.Price) ?? 0
                })
                .ToList();

            var artistNames = db.Artists.ToDictionary(a => a.ArtistId, a => a.Name);

            var model = new AdminDashboardViewModel
            {
                Revenue = salesByArtist.Sum(x => x.Revenue),
                SoldTickets = salesByArtist.Sum(x => x.Sold),
                TotalSeats = salesByArtist.Sum(x => x.Total),
                ConcertCount = db.Concerts.Count(),
                UpcomingConcertCount = db.Concerts.Count(c => c.Date >= now),
                UserCount = db.Users.Count(),
                SalesByArtist = salesByArtist
                    .Select(x => new ArtistSalesRow
                    {
                        ArtistName = artistNames.ContainsKey(x.ArtistId) ? artistNames[x.ArtistId] : "Sanatçı #" + x.ArtistId,
                        Sold = x.Sold,
                        Total = x.Total,
                        Revenue = x.Revenue
                    })
                    .OrderByDescending(x => x.Revenue)
                    .ToList(),
                UpcomingConcerts = db.Concerts
                    .Where(c => c.Date >= now)
                    .OrderBy(c => c.Date)
                    .Take(5)
                    .ToList()
            };

            return View(model);
        }

        // GET: /Admin/Concerts?q=...&filter=upcoming|past
        public ActionResult Concerts(string q, string filter)
        {
            var now = DateTime.Now;
            var query = db.Concerts.AsQueryable();

            if (!string.IsNullOrWhiteSpace(q))
            {
                var term = q.Trim();
                query = query.Where(c =>
                    c.ArtistName.Contains(term) ||
                    c.ConcertName.Contains(term) ||
                    c.Location.Contains(term));
            }

            if (filter == "upcoming")
                query = query.Where(c => c.Date >= now);
            else if (filter == "past")
                query = query.Where(c => c.Date < now);

            ViewBag.Query = q;
            ViewBag.Filter = filter;
            ViewBag.TotalCount = db.Concerts.Count();

            return View(query.OrderBy(c => c.Date).ToList());
        }

        // GET: /Admin/Create
        [HttpGet]
        public ActionResult Create()
        {
            var model = new ConcertFormViewModel
            {
                // Varsayılan: bir hafta sonra, 21:00
                Date = DateTime.Today.AddDays(7).AddHours(21)
            };
            return View("ConcertForm", model);
        }

        // POST: /Admin/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(ConcertFormViewModel model)
        {
            if (!ModelState.IsValid)
                return View("ConcertForm", model);

            var concert = new Concert();
            model.ApplyTo(concert);
            db.Concerts.Add(concert);
            db.SaveChanges();

            TempData["AdminSuccess"] = "\"" + concert.ConcertName + "\" eklendi.";
            return RedirectToAction("Concerts");
        }

        // GET: /Admin/Edit/5
        [HttpGet]
        public ActionResult Edit(int id)
        {
            var concert = db.Concerts.Find(id);
            if (concert == null)
                return HttpNotFound();

            return View("ConcertForm", ConcertFormViewModel.FromConcert(concert));
        }

        // POST: /Admin/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(ConcertFormViewModel model)
        {
            var concert = db.Concerts.Find(model.Id);
            if (concert == null)
                return HttpNotFound();

            if (!ModelState.IsValid)
                return View("ConcertForm", model);

            model.ApplyTo(concert);
            db.SaveChanges();

            TempData["AdminSuccess"] = "\"" + concert.ConcertName + "\" güncellendi.";
            return RedirectToAction("Concerts");
        }

        // POST: /Admin/Delete/5
        // Silme işlemi GET ile yapılırsa bir link ya da resim etiketiyle tetiklenebilir,
        // bu yüzden sadece POST + anti-forgery token ile kabul ediliyor.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Delete(int id)
        {
            var concert = db.Concerts.Find(id);
            if (concert != null)
            {
                db.Concerts.Remove(concert);
                db.SaveChanges();
                TempData["AdminSuccess"] = "\"" + concert.ConcertName + "\" silindi.";
            }
            return RedirectToAction("Concerts");
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
                db.Dispose();
            base.Dispose(disposing);
        }
    }
}
