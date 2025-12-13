using System.Collections.Generic;

namespace CodePassMvc.Models
{
    public static class ConcertData
    {
        public static List<Concert> Concerts = new List<Concert>
        {
            new Concert { Id = 1, ArtistName = "Tarkan", ConcertName = "Harbiye Open Air" },
            new Concert { Id = 2, ArtistName = "Sezen Aksu", ConcertName = "Zorlu PSM" },
            new Concert { Id = 3, ArtistName = "Manga", ConcertName = "IF Performance Hall" }
        };
    }
}
