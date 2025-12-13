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
            _seats.Clear();
            GenerateSeats();
        }

        // Koltukları oluştur
        private void GenerateSeats()
        {
            int seatId = 1;

            var artistIds = new List<int> { 1, 2, 3, 4, 5,6,7,8,9,10,11,12,13,14,15,16,17,18,19,20,21,22,23,24,25,26,27,28,29,30,31,32 };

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

                // C BLOK
                for (int row = 1; row <= 7; row++)
                {
                    for (int number = 1; number <= 15; number++)
                    {
                        _seats.Add(new Seat
                        {
                            SeatId = seatId++,
                            ArtistId = artistId,
                            Block = "C",
                            Row = row,
                            Number = number,
                            Price = 300,
                            IsAvailable = true
                        });
                    }
                }

                // D BLOK
                for (int row = 1; row <= 10; row++)
                {
                    for (int number = 1; number <= 20; number++)
                    {
                        _seats.Add(new Seat
                        {
                            SeatId = seatId++,
                            ArtistId = artistId,
                            Block = "D",
                            Row = row,
                            Number = number,
                            Price = 250,
                            IsAvailable = true
                        });
                    }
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
            ViewBag.ArtistId = artistId;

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
        public ActionResult Reserve(List<int> seatIds, int artistId)
        {
            var cart = GetCart();

            foreach (var id in seatIds)
            {
                var seat = _seats.FirstOrDefault(s => s.SeatId == id && s.ArtistId == artistId);

                if (seat != null && seat.IsAvailable)
                {
                    seat.IsAvailable = false;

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
