using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.Mvc;
using CodePassMvc.Models;

namespace CodePassMvc.Controllers
{
    public class HomeController : Controller
    {
        private readonly CodePassContext db = new CodePassContext();

        /// <summary>Bilet alınabilecek (tarihi geçmemiş) konserler, en yakın tarih önce.</summary>
        private IQueryable<Artist> UpcomingArtists()
        {
            var now = DateTime.Now;
            return db.Artists
                .Where(a => a.EventDate >= now)
                .OrderBy(a => a.EventDate);
        }

        private List<CityCount> CityCounts()
        {
            return UpcomingArtists()
                .GroupBy(a => a.City)
                .Select(g => new CityCount { City = g.Key, Count = g.Count() })
                .OrderBy(c => c.City)
                .ToList();
        }

        public ActionResult Index()
        {
            var upcoming = UpcomingArtists().Take(9).ToList();

            ViewBag.Featured = upcoming.FirstOrDefault();
            ViewBag.Cities = CityCounts();
            ViewBag.TotalCount = UpcomingArtists().Count();

            return View(upcoming.Skip(1).ToList());
        }

        public ActionResult Concerts(string q, string city, string sort = "date")
        {
            var concerts = UpcomingArtists();

            if (!string.IsNullOrWhiteSpace(q))
            {
                var term = q.Trim();
                concerts = concerts.Where(a =>
                    a.Name.Contains(term) ||
                    a.City.Contains(term) ||
                    a.Venue.Contains(term));
            }

            if (!string.IsNullOrWhiteSpace(city))
                concerts = concerts.Where(a => a.City == city);

            switch ((sort ?? "").ToLowerInvariant())
            {
                case "az":
                    concerts = concerts.OrderBy(a => a.Name);
                    break;
                case "price":
                    concerts = concerts.OrderBy(a => a.BasePrice).ThenBy(a => a.EventDate);
                    break;
                default:
                    sort = "date";
                    concerts = concerts.OrderBy(a => a.EventDate);
                    break;
            }

            ViewBag.Query = q;
            ViewBag.City = city;
            ViewBag.Sort = sort;
            ViewBag.Cities = CityCounts();

            return View(concerts.ToList());
        }

        public ActionResult ConcertDetail(int id)
        {
            var artist = db.Artists.Find(id);
            if (artist == null)
                return HttpNotFound();

            var now = DateTime.Now;

            // Önce aynı mekandaki, sonra aynı şehirdeki, en son en yakın tarihli diğer konserler.
            var others = db.Artists
                .Where(x => x.ArtistId != artist.ArtistId && x.EventDate >= now)
                .OrderByDescending(x => x.Venue == artist.Venue)
                .ThenByDescending(x => x.City == artist.City)
                .ThenBy(x => x.EventDate)
                .Take(4)
                .ToList();

            ViewBag.Others = others;
            return View(artist);
        }

        public ActionResult About()
        {
            return View();
        }

        public ActionResult Contact()
        {
            return View();
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
                db.Dispose();
            base.Dispose(disposing);
        }
    }

    public class CityCount
    {
        public string City { get; set; }
        public int Count { get; set; }
    }
}
