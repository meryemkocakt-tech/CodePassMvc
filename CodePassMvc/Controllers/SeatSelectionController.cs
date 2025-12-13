using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.Mvc;
using CodePassMvc.Models;

namespace CodePassMvc.Controllers
{
    public class SeatSelectionController : Controller
    {
        // Sanki DB varmış gibi geçici liste
        private static List<Seat> _seats = new List<Seat>();

        public SeatSelectionController()
        {
            // Koltuk listesi boşsa doldur (örnek veri)
            if (!_seats.Any())
            {
                GenerateSeats();
            }
        }

        // Koltukları oluştur
        private void GenerateSeats()
        {
            int seatId = 1;

            // --- A BLOK (sahne önü) ---
            for (int row = 1; row <= 8; row++)
            {
                for (int number = 1; number <= 18; number++)
                {
                    _seats.Add(new Seat
                    {
                        SeatId = seatId++,
                        ArtistId = 1,
                        Block = "A",
                        Row = row,
                        Number = number,
                        Price = 350,
                        IsAvailable = true
                    });
                }
            }

            // --- B BLOK (sol taraf) ---
            for (int row = 1; row <= 7; row++)
            {
                for (int number = 1; number <= 15; number++)
                {
                    _seats.Add(new Seat
                    {
                        SeatId = seatId++,
                        ArtistId = 1,
                        Block = "B",
                        Row = row,
                        Number = number,
                        Price = 300,
                        IsAvailable = true
                    });
                }
            }

            // --- C BLOK (sağ taraf) ---
            for (int row = 1; row <= 7; row++)
            {
                for (int number = 1; number <= 15; number++)
                {
                    _seats.Add(new Seat
                    {
                        SeatId = seatId++,
                        ArtistId = 1,
                        Block = "C",
                        Row = row,
                        Number = number,
                        Price = 300,
                        IsAvailable = true
                    });
                }
            }

            // --- D BLOK (arka geniş blok) ---
            for (int row = 1; row <= 10; row++)
            {
                for (int number = 1; number <= 20; number++)
                {
                    _seats.Add(new Seat
                    {
                        SeatId = seatId++,
                        ArtistId = 1,
                        Block = "D",
                        Row = row,
                        Number = number,
                        Price = 250,
                        IsAvailable = true
                    });
                }
            }
        }

        // --- SEPETİ SESSION'DAN GETİR ---
        private List<CartItem> GetCart()
        {
            if (Session["cart"] == null)
                Session["cart"] = new List<CartItem>();

            return (List<CartItem>)Session["cart"];
        }

        // --- KOLTUK SEÇİM SAYFASI ---
        public ActionResult Select(int artistId = 1)
        {
            var seats = _seats
                .Where(s => s.ArtistId == artistId)
                .OrderBy(s => s.Block)
                .ThenBy(s => s.Row)
                .ThenBy(s => s.Number)
                .ToList();

            return View(seats);
        }

        // --- KOLTUK REZERVASYONU + SEPETE EKLEME ---
        [HttpPost]
        public ActionResult Reserve(List<int> seatIds, int artistId = 1)
        {
            if (seatIds == null || seatIds.Count == 0)
                return Json(new { success = false, message = "No seats selected." });

            var cart = GetCart();

            foreach (var id in seatIds)
            {
                var seat = _seats.FirstOrDefault(s => s.SeatId == id && s.ArtistId == artistId);

                if (seat != null && seat.IsAvailable)
                {
                    // Koltuğu rezerve et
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

            return Json(new { success = true });
        }
    }
}
