using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Data.Entity.Infrastructure;
using System.Linq;
using System.Security.Cryptography;
using System.Web.Mvc;
using CodePassMvc.Helpers;
using CodePassMvc.Models;

namespace CodePassMvc.Controllers
{
    /// <summary>
    /// Akış: Sepet → kart formu (Index/Pay) → 3D Secure kodu (ThreeDSecure/Confirm3D) → sipariş + bilet (Success).
    /// Koltuklar sadece Confirm3D'de, sipariş kaydedilirken satılmış olur.
    /// </summary>
    public class PaymentController : Controller
    {
        private readonly CodePassContext db = new CodePassContext();

        private List<CartItem> Cart
        {
            get { return Session["cart"] as List<CartItem> ?? new List<CartItem>(); }
        }

        private string CurrentUser
        {
            get { return Session["User"] as string; }
        }

        /// <summary>Giriş yoksa giriş sayfasına gönderir, girişten sonra ödemeye geri döner.</summary>
        private ActionResult RequireLogin()
        {
            if (CurrentUser != null)
                return null;

            Session["ReturnUrl"] = Url.Action("Index", "Payment");
            TempData["LoginRequired"] = true;
            return RedirectToAction("Auth", "Account");
        }

        // GET: /Payment
        public ActionResult Index()
        {
            var login = RequireLogin();
            if (login != null) return login;

            if (Cart.Count == 0)
                return RedirectToAction("Concerts", "Home");

            ViewBag.Artist = db.Artists.Find(Cart[0].ArtistId);
            return View(new PaymentViewModel { Cart = Cart });
        }

        // POST: /Payment/Pay
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Pay(PaymentViewModel model)
        {
            var login = RequireLogin();
            if (login != null) return login;

            if (Cart.Count == 0)
                return RedirectToAction("Concerts", "Home");

            model.Cart = Cart;

            if (!ModelState.IsValid)
            {
                ViewBag.Artist = db.Artists.Find(model.Cart[0].ArtistId);
                return View("Index", model);
            }

            var digits = model.CardDigits;
            Session["PendingPayment"] = new PendingPayment
            {
                CardLast4 = digits.Substring(digits.Length - 4),
                Total = model.Total
            };

            return RedirectToAction("ThreeDSecure");
        }

        // GET: /Payment/ThreeDSecure
        public ActionResult ThreeDSecure()
        {
            var login = RequireLogin();
            if (login != null) return login;

            var pending = Session["PendingPayment"] as PendingPayment;
            if (pending == null || Cart.Count == 0)
                return RedirectToAction("Index");

            return View(pending);
        }

        // POST: /Payment/Confirm3D
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Confirm3D(string code)
        {
            var login = RequireLogin();
            if (login != null) return login;

            var pending = Session["PendingPayment"] as PendingPayment;
            var cart = Cart;
            if (pending == null || cart.Count == 0)
                return RedirectToAction("Index");

            code = (code ?? "").Trim();
            if (code.Length != 6 || !code.All(char.IsDigit))
            {
                ViewBag.Error = Lang.T("6 haneli kodu gir.", "Enter the 6-digit code.");
                return View("ThreeDSecure", pending);
            }

            // Sepet oluşturulduktan sonra fiyat ya da durum değişmiş olabilir: her şeyi veritabanından tekrar oku.
            var seatIds = cart.Select(c => c.SeatId).ToList();
            var artistId = cart[0].ArtistId;
            var seats = db.Seats.Where(s => seatIds.Contains(s.SeatId) && s.ArtistId == artistId).ToList();
            var artist = db.Artists.Find(artistId);

            if (artist == null || artist.IsPast || seats.Count != seatIds.Count)
                return Fail(Lang.T("Bu konser artık satışta değil.", "This concert is no longer on sale."));

            var taken = seats.Where(s => !s.IsAvailable).ToList();
            if (taken.Any())
            {
                var names = string.Join(", ", taken.Select(s => s.Block + "-" + s.Row + "-" + s.Number));
                return Fail(Lang.T(
                    names + " koltuklarını az önce başkası aldı. Ödeme alınmadı; lütfen başka koltuk seç.",
                    "Someone else bought " + names + " a moment ago. You have not been charged. Please pick other seats."));
            }

            var order = new Order
            {
                Code = NewOrderCode(),
                Username = CurrentUser,
                ArtistId = artistId,
                CreatedAt = DateTime.Now,
                CardLast4 = pending.CardLast4,
                Total = seats.Sum(s => s.Price),
                Items = seats
                    .OrderBy(s => s.Block).ThenBy(s => s.Row).ThenBy(s => s.Number)
                    .Select(s => new OrderItem
                    {
                        SeatId = s.SeatId,
                        Block = s.Block,
                        Row = s.Row,
                        Number = s.Number,
                        Price = s.Price
                    }).ToList()
            };

            foreach (var seat in seats)
                seat.IsAvailable = false;

            db.Orders.Add(order);

            try
            {
                db.SaveChanges();
            }
            catch (DbUpdateConcurrencyException)
            {
                // Aynı anda başka biri aynı koltuğu aldı; RowVersion değiştiği için hiçbir şey kaydedilmedi.
                return Fail(Lang.T("Koltuklarından biri aynı anda başkası tarafından alındı. Ödeme alınmadı; lütfen başka koltuk seç.", "One of your seats was bought by someone else at the same moment. You have not been charged. Please pick other seats."));
            }

            Session["cart"] = null;
            Session["PendingPayment"] = null;

            return RedirectToAction("Success", new { id = order.Code });
        }

        // GET: /Payment/Success/CP-XXXXXX
        public ActionResult Success(string id)
        {
            var login = RequireLogin();
            if (login != null) return login;

            var user = CurrentUser;
            var order = db.Orders
                .Include("Items")
                .Include("Artist")
                .FirstOrDefault(o => o.Code == id && o.Username == user);

            if (order == null)
                return RedirectToAction("Orders", "Account");

            return View(order);
        }

        public ActionResult Fail()
        {
            return View();
        }

        private ActionResult Fail(string message)
        {
            Session["cart"] = null;
            Session["PendingPayment"] = null;
            TempData["PaymentError"] = message;
            return RedirectToAction("Fail");
        }

        private string NewOrderCode()
        {
            // Karışabilecek karakterler (0/O, 1/I) çıkarıldı.
            const string alphabet = "ABCDEFGHJKLMNPQRSTUVWXYZ23456789";
            var bytes = new byte[6];

            using (var rng = RandomNumberGenerator.Create())
            {
                while (true)
                {
                    rng.GetBytes(bytes);
                    var code = "CP-" + new string(bytes.Select(b => alphabet[b % alphabet.Length]).ToArray());
                    if (!db.Orders.Any(o => o.Code == code))
                        return code;
                }
            }
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
                db.Dispose();
            base.Dispose(disposing);
        }
    }
}
