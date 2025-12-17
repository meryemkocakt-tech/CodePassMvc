using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.Mvc;
using CodePassMvc.Models;

namespace CodePassMvc.Controllers
{
    public class SeatSelectionController : Controller
    {
       
        private static List<Seat> _seats = new List<Seat>();

        public SeatSelectionController()
        {
            
            if (_seats.Count == 0)
            {
                GenerateSeats();
            }
        }

        private void GenerateSeats()
        {
            int seatId = 1;
            
            var artistIds = Enumerable.Range(1, 32).ToList();

            foreach (var artistId in artistIds)
            {
                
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
                
            }
        }

       
        private List<CartItem> GetCart()
        {
            if (Session["cart"] == null)
                Session["cart"] = new List<CartItem>();

            return (List<CartItem>)Session["cart"];
        }

      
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

 
        [HttpPost]
        public ActionResult Reserve(List<int> seatIds, int artistId)
        {
            try
            {
                var cart = GetCart();

                foreach (var id in seatIds)
                {
                    
                    var seat = _seats.FirstOrDefault(s => s.SeatId == id);

                  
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
            catch (Exception ex)
            {
                
                return Json(new { success = false, message = ex.Message });
            }
        }
    }
}