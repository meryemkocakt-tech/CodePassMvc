using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace CodePassMvc.Models
{
    public class Seat
    {
        public int SeatId { get; set; }            // Her koltuğun benzersiz ID'si
        public int ArtistId { get; set; }          // Hangi sanatçı/konser için

        public string Block { get; set; }          // A, B, C, D... Harbiye blokları
        public int Row { get; set; }               // Sıra numarası (1,2,3...)
        public int Number { get; set; }            // Koltuk numarası (1-40)

        public bool IsAvailable { get; set; }      // Satılmış mı? true = boş
        public decimal Price { get; set; }         // Koltuk fiyatı

        // Artist ile ilişki (Artist.cs'deki Seats listesini besler)
        public virtual Artist Artist { get; set; }
    }
}
