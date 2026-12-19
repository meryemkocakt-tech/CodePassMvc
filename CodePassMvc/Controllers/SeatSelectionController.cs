using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.Mvc;
using CodePassMvc.Models;

namespace CodePassMvc.Controllers
{
    public class SeatSelectionController : Controller
    {
        public const int MaxSeatsPerOrder = 10;

        private readonly CodePassContext db = new CodePassContext();

        private List<CartItem> GetCart()
        {
            var cart = Session["cart"] as List<CartItem>;
            if (cart == null)
            {
                cart = new List<CartItem>();
                Session["cart"] = cart;
            }
            return cart;
        }

        public ActionResult Select(int artistId = 0)
        {
            var artist = db.Artists.Find(artistId);
            if (artist == null)
                return HttpNotFound();

            if (artist.IsPast)
                return RedirectToAction("ConcertDetail", "Home", new { id = artistId });

            var seats = db.Seats
                .Where(s => s.ArtistId == artistId)
                .OrderBy(s => s.Block)
                .ThenBy(s => s.Row)
                .ThenBy(s => s.Number)
                .ToList();

            ViewBag.Artist = artist;
            ViewBag.CartSeatIds = GetCart()
                .Where(c => c.ArtistId == artistId)
                .Select(c => c.SeatId)
                .ToList();

            return View(seats);
        }

        /// <summary>
        /// Seçilen koltukları sepete koyar. Koltuk burada satılmış sayılmaz;
        /// ödeme tamamlanmadan çıkan kullanıcı koltuğu kilitlemiş olmaz.
        /// Sepet tek konserlik: başka bir konserden koltuk seçilirse sepet yenilenir.
        /// </summary>
        [HttpPost]
        public JsonResult Reserve(List<int> seatIds, int artistId)
        {
            seatIds = (seatIds ?? new List<int>()).Distinct().ToList();

            if (seatIds.Count == 0)
                return Json(new { success = false, message = "Lütfen en az bir koltuk seçin." });

            if (seatIds.Count > MaxSeatsPerOrder)
                return Json(new { success = false, message = "Tek seferde en fazla " + MaxSeatsPerOrder + " koltuk alabilirsiniz." });

            var artist = db.Artists.Find(artistId);
            if (artist == null || artist.IsPast)
                return Json(new { success = false, message = "Bu konser için bilet satışı yapılmıyor." });

            var seats = db.Seats
                .Where(s => s.ArtistId == artistId && seatIds.Contains(s.SeatId))
                .ToList();

            if (seats.Count != seatIds.Count)
                return Json(new { success = false, message = "Seçilen koltuklardan bazıları bulunamadı. Sayfayı yenileyin." });

            var sold = seats.Where(s => !s.IsAvailable).ToList();
            if (sold.Any())
            {
                var names = string.Join(", ", sold.Select(s => s.Block + "-" + s.Row + "-" + s.Number));
                return Json(new { success = false, message = "Bu koltuklar az önce satıldı: " + names + ". Sayfayı yenileyip başka koltuk seçin." });
            }

            var cart = GetCart();
            cart.Clear();
            cart.AddRange(seats
                .OrderBy(s => s.Block).ThenBy(s => s.Row).ThenBy(s => s.Number)
                .Select(s => new CartItem
                {
                    SeatId = s.SeatId,
                    ArtistId = artist.ArtistId,
                    ArtistName = artist.Name,
                    Block = s.Block,
                    Row = s.Row,
                    Number = s.Number,
                    Price = s.Price
                }));

            return Json(new { success = true, redirect = Url.Action("Index", "Payment") });
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
                db.Dispose();
            base.Dispose(disposing);
        }
    }
}
