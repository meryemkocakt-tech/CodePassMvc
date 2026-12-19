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

        public ActionResult Index(string search)
        {
            var artists = UpcomingArtists();

            if (!string.IsNullOrWhiteSpace(search))
            {
                var term = search.Trim();
                artists = artists.Where(a => a.Name.Contains(term));
            }

            return View(artists.ToList());
        }

        public ActionResult Concerts(string q, string sort = "upcoming")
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

            switch ((sort ?? "").ToLowerInvariant())
            {
                case "az":
                    concerts = concerts.OrderBy(a => a.Name);
                    break;
                case "za":
                    concerts = concerts.OrderByDescending(a => a.Name);
                    break;
                default:
                    concerts = concerts.OrderBy(a => a.EventDate);
                    break;
            }

            ViewBag.Sort = sort;
            ViewBag.Query = q;
            return View(concerts.ToList());
        }

        public ActionResult ConcertDetail(int id)
        {
            var artist = db.Artists.Find(id);
            if (artist == null)
                return HttpNotFound();

            var now = DateTime.Now;
            ViewBag.OtherEvents = db.Artists
                .Where(x => x.Venue == artist.Venue && x.ArtistId != artist.ArtistId && x.EventDate >= now)
                .OrderBy(x => x.EventDate)
                .Take(6)
                .ToList();

            return View(artist);
        }

        public ActionResult About()
        {
            ViewBag.Message = "CodePass is a concert discovery platform.";
            return View();
        }

        public ActionResult Contact()
        {
            ViewBag.Message = "Contact us!";
            return View();
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
                db.Dispose();
            base.Dispose(disposing);
        }
    }
}
