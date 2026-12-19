using System;
using System.Data.Entity;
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

            var seatTotals = db.Seats
                .GroupBy(s => s.ArtistId)
                .Select(g => new { ArtistId = g.Key, Total = g.Count() })
                .ToDictionary(x => x.ArtistId, x => x.Total);

            var sales = db.OrderItems
                .GroupBy(i => i.Order.ArtistId)
                .Select(g => new { ArtistId = g.Key, Sold = g.Count(), Revenue = g.Sum(i => i.Price) })
                .ToList();

            var artistNames = db.Artists.ToDictionary(a => a.ArtistId, a => a.Name);

            var model = new AdminDashboardViewModel
            {
                Revenue = sales.Sum(x => x.Revenue),
                SoldTickets = sales.Sum(x => x.Sold),
                TotalSeats = seatTotals.Values.Sum(),
                OrderCount = db.Orders.Count(),
                ConcertCount = artistNames.Count,
                UpcomingConcertCount = db.Artists.Count(a => a.EventDate >= now),
                UserCount = db.Users.Count(),
                SalesByArtist = sales
                    .Select(x => new ArtistSalesRow
                    {
                        ArtistName = artistNames.ContainsKey(x.ArtistId) ? artistNames[x.ArtistId] : "#" + x.ArtistId,
                        Sold = x.Sold,
                        Total = seatTotals.ContainsKey(x.ArtistId) ? seatTotals[x.ArtistId] : 0,
                        Revenue = x.Revenue
                    })
                    .OrderByDescending(x => x.Revenue)
                    .Take(10)
                    .ToList(),
                UpcomingConcerts = db.Artists
                    .Where(a => a.EventDate >= now)
                    .OrderBy(a => a.EventDate)
                    .Take(5)
                    .ToList(),
                RecentOrders = db.Orders
                    .Include(o => o.Artist)
                    .Include(o => o.Items)
                    .OrderByDescending(o => o.CreatedAt)
                    .Take(6)
                    .ToList()
            };

            return View(model);
        }

        // GET: /Admin/Concerts?q=...&filter=upcoming|past
        public ActionResult Concerts(string q, string filter)
        {
            var now = DateTime.Now;
            var query = db.Artists.AsQueryable();

            if (!string.IsNullOrWhiteSpace(q))
            {
                var term = q.Trim();
                query = query.Where(a =>
                    a.Name.Contains(term) ||
                    a.City.Contains(term) ||
                    a.Venue.Contains(term));
            }

            if (filter == "upcoming")
                query = query.Where(a => a.EventDate >= now);
            else if (filter == "past")
                query = query.Where(a => a.EventDate < now);

            var rows = query
                .OrderBy(a => a.EventDate)
                .Select(a => new
                {
                    Artist = a,
                    Sold = a.Seats.Count(s => !s.IsAvailable),
                    TotalSeats = a.Seats.Count(),
                    HasOrders = db.Orders.Any(o => o.ArtistId == a.ArtistId)
                })
                .ToList()
                .Select(x => new AdminConcertRow
                {
                    Artist = x.Artist,
                    Sold = x.Sold,
                    TotalSeats = x.TotalSeats,
                    HasOrders = x.HasOrders
                })
                .ToList();

            ViewBag.Query = q;
            ViewBag.Filter = filter;
            ViewBag.TotalCount = db.Artists.Count();

            return View(rows);
        }

        // GET: /Admin/Create
        [HttpGet]
        public ActionResult Create()
        {
            var model = new ConcertFormViewModel
            {
                // Varsayılan: bir ay sonra, 21:00
                EventDate = DateTime.Today.AddMonths(1).AddHours(21),
                BasePrice = 300
            };
            return View("ConcertForm", model);
        }

        // POST: /Admin/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(ConcertFormViewModel model)
        {
            if (model.EventDate.HasValue && model.EventDate.Value < DateTime.Now)
                ModelState.AddModelError("EventDate", "Geçmiş bir tarihe konser eklenemez.");

            if (!ModelState.IsValid)
                return View("ConcertForm", model);

            var artist = new Artist();
            model.ApplyTo(artist);
            db.Artists.Add(artist);
            db.Seats.AddRange(SeatLayout.CreateFor(artist));
            db.SaveChanges();

            TempData["AdminSuccess"] = "\"" + artist.Name + "\" konseri eklendi ve koltukları oluşturuldu.";
            return RedirectToAction("Concerts");
        }

        // GET: /Admin/Edit/5
        [HttpGet]
        public ActionResult Edit(int id)
        {
            var artist = db.Artists.Find(id);
            if (artist == null)
                return HttpNotFound();

            return View("ConcertForm", ConcertFormViewModel.FromArtist(artist));
        }

        // POST: /Admin/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(ConcertFormViewModel model)
        {
            var artist = db.Artists.Find(model.Id);
            if (artist == null)
                return HttpNotFound();

            if (!ModelState.IsValid)
                return View("ConcertForm", model);

            var priceChanged = artist.BasePrice != model.BasePrice.Value;
            model.ApplyTo(artist);

            // Fiyat değiştiyse sadece henüz satılmamış koltukların fiyatı güncellenir;
            // satılmış biletlerin fiyatı siparişte kayıtlı kalır.
            if (priceChanged)
            {
                foreach (var seat in db.Seats.Where(s => s.ArtistId == artist.ArtistId && s.IsAvailable).ToList())
                    seat.Price = seat.Block == "A" ? artist.BasePrice + SeatLayout.BlockAPremium : artist.BasePrice;
            }

            db.SaveChanges();

            TempData["AdminSuccess"] = "\"" + artist.Name + "\" güncellendi.";
            return RedirectToAction("Concerts");
        }

        // POST: /Admin/Delete/5
        // Silme sadece POST + anti-forgery token ile; GET ile olsaydı bir linkle tetiklenebilirdi.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Delete(int id)
        {
            var artist = db.Artists.Find(id);
            if (artist == null)
                return RedirectToAction("Concerts");

            if (db.Orders.Any(o => o.ArtistId == id))
            {
                TempData["AdminError"] = "\"" + artist.Name + "\" için satılmış bilet var, bu yüzden silinemez. Bilgilerini düzenleyebilirsin.";
                return RedirectToAction("Concerts");
            }

            db.Artists.Remove(artist); // Koltuklar veritabanında cascade ile silinir.
            db.SaveChanges();

            TempData["AdminSuccess"] = "\"" + artist.Name + "\" silindi.";
            return RedirectToAction("Concerts");
        }

        // GET: /Admin/Users
        public ActionResult Users()
        {
            var users = db.Users
                .OrderByDescending(u => u.Role == "Admin")
                .ThenBy(u => u.Username)
                .ToList();

            var orderCounts = db.Orders
                .GroupBy(o => o.Username)
                .Select(g => new { g.Key, Count = g.Count() })
                .ToDictionary(x => x.Key, x => x.Count);

            ViewBag.OrderCounts = orderCounts;
            ViewBag.CurrentUser = Session["User"] as string;
            return View(users);
        }

        // POST: /Admin/SetRole/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult SetRole(int id, bool makeAdmin)
        {
            var user = db.Users.Find(id);
            if (user == null)
                return RedirectToAction("Users");

            // Kendi yetkini kaldırırsan panele bir daha giremezsin.
            if (!makeAdmin && user.Username == (Session["User"] as string))
            {
                TempData["AdminError"] = "Kendi admin yetkini kaldıramazsın.";
                return RedirectToAction("Users");
            }

            user.Role = makeAdmin ? "Admin" : "User";
            db.SaveChanges();

            TempData["AdminSuccess"] = makeAdmin
                ? "@" + user.Username + " artık admin. Yetkinin geçerli olması için çıkış yapıp tekrar girmesi gerekir."
                : "@" + user.Username + " artık normal üye.";
            return RedirectToAction("Users");
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
                db.Dispose();
            base.Dispose(disposing);
        }
    }
}
