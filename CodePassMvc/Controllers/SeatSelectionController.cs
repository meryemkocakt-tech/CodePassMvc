using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.Mvc;
using CodePassMvc.Models;

namespace CodePassMvc.Controllers
{
    public class SeatSelectionController : Controller
    {
        // 1. ÖNEMLİ: 'static' kelimesi verilerin hafızada silinmeden tutulmasını sağlar.
        private static List<Seat> _seats = new List<Seat>();

        public SeatSelectionController()
        {
            // 2. ÖNEMLİ: Eğer koltuklar zaten oluşturulduysa, TEKRAR OLUŞTURMA!
            // Bu kontrol sayesinde "X" işaretlerin silinmez.
            if (_seats.Count == 0)
            {
                GenerateSeats();
            }
        }

        private void GenerateSeats()
        {
            int seatId = 1;
            // 32 Sanatçı için örnek koltuklar
            var artistIds = Enumerable.Range(1, 32).ToList();

            foreach (var artistId in artistIds)
            {
                // A BLOK
                for (int row = 1; row <= 8; row++)
                {
                    for (int number = 1; number <= 18; number++)
                    {
                        _seats.Add(new Seat
                        {
                            SeatId = seatId++,
                            ArtistId = artistId,
                            Block = "A",
                            Row = row,
                            Number = number,
                            Price = 350,
                            IsAvailable = true
                        });
                    }
                }
                // B BLOK
                for (int row = 1; row <= 7; row++)
                {
                    for (int number = 1; number <= 15; number++)
                    {
                        _seats.Add(new Seat
                        {
                            SeatId = seatId++,
                            ArtistId = artistId,
                            Block = "B",
                            Row = row,
                            Number = number,
                            Price = 300,
                            IsAvailable = true
                        });
                    }
                }
                // Diğer bloklar (Kısalttım, mantık aynı)
            }
        }

        // Sepeti getir
        private List<CartItem> GetCart()
        {
            if (Session["cart"] == null)
                Session["cart"] = new List<CartItem>();

            return (List<CartItem>)Session["cart"];
        }

        // Sayfayı Açma Kısmı
        public ActionResult Select(int artistId = 1)
        {
            ViewBag.ArtistId = artistId;

            // Sadece o sanatçının koltuklarını getir
            var seats = _seats
                .Where(s => s.ArtistId == artistId)
                .OrderBy(s => s.Block)
                .ThenBy(s => s.Row)
                .ThenBy(s => s.Number)
                .ToList();

            return View(seats);
        }

        // --- AJAX İLE SATIN ALMA KISMI ---
        [HttpPost]
        public ActionResult Reserve(List<int> seatIds, int artistId)
        {
            try
            {
                var cart = GetCart();

                foreach (var id in seatIds)
                {
                    // Koltuğu ANA LİSTEDEN (static listeden) bul
                    var seat = _seats.FirstOrDefault(s => s.SeatId == id);

                    // Koltuk var mı ve BOŞ MU?
                    if (seat != null && seat.IsAvailable)
                    {
                        // 3. ÖNEMLİ: Koltuğu DOLU yapıyoruz. 
                        // static liste olduğu için bu değişiklik kalıcı olur.
                        seat.IsAvailable = false;

                        // Sepete ekle
                        cart.Add(new CartItem
                        {
                            SeatId = seat.SeatId,
                            Row = seat.Row,
                            Number = seat.Number,
                            Block = seat.Block,
                            Price = seat.Price
                        });
                    }
                }

                // Başarılı dönüşü
                return Json(new { success = true });
            }
            catch (Exception ex)
            {
                // Hata varsa görelim
                return Json(new { success = false, message = ex.Message });
            }
        }
    }
}