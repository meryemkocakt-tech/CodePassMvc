using System.Collections.Generic;

namespace CodePassMvc.Models
{
    /// <summary>
    /// Her konser için aynı salon düzeni: A bloğu 8 sıra x 18 koltuk, B bloğu 7 sıra x 15 koltuk.
    /// (Başlangıç verisi Migrations/Configuration.cs'te aynı sayılarla toplu SQL olarak eklenir.)
    /// </summary>
    public static class SeatLayout
    {
        public const int BlockARows = 8;
        public const int BlockASeatsPerRow = 18;
        public const int BlockBRows = 7;
        public const int BlockBSeatsPerRow = 15;
        public const decimal BlockAPremium = 50m;

        public static List<Seat> CreateFor(Artist artist)
        {
            var seats = new List<Seat>();

            for (int row = 1; row <= BlockARows; row++)
                for (int number = 1; number <= BlockASeatsPerRow; number++)
                    seats.Add(NewSeat(artist, "A", row, number, artist.BasePrice + BlockAPremium));

            for (int row = 1; row <= BlockBRows; row++)
                for (int number = 1; number <= BlockBSeatsPerRow; number++)
                    seats.Add(NewSeat(artist, "B", row, number, artist.BasePrice));

            return seats;
        }

        private static Seat NewSeat(Artist artist, string block, int row, int number, decimal price)
        {
            return new Seat
            {
                ArtistId = artist.ArtistId,
                Artist = artist,
                Block = block,
                Row = row,
                Number = number,
                Price = price,
                IsAvailable = true
            };
        }
    }
}
