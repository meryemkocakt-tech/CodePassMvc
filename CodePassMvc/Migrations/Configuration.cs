namespace CodePassMvc.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    using System.Linq;
    using CodePassMvc.Models;

    internal sealed class Configuration : DbMigrationsConfiguration<CodePassContext>
    {
        public Configuration()
        {
            AutomaticMigrationsEnabled = false;
        }

        /// <summary>
        /// Her migration'dan sonra (ve uygulama açılışında) çalışır.
        /// Sadece eksik olanı ekler; admin panelinden yapılan değişikliklerin üzerine yazmaz.
        /// </summary>
        protected override void Seed(CodePassContext context)
        {
            if (!context.Artists.Any())
            {
                foreach (var a in StarterArtists())
                    context.Artists.Add(a);
                context.SaveChanges();
            }

            // Koltuğu olmayan her konser için salon düzenini oluştur.
            // EF koltukları tek tek eklediği için (~8.000 ayrı komut) ilk açılış dakikalar sürüyordu;
            // bu yüzden hepsi tek bir SQL komutuyla ekleniyor. Düzen SeatLayout ile aynı.
            context.Database.ExecuteSqlCommand(BulkInsertMissingSeatsSql);
        }

        private static readonly string BulkInsertMissingSeatsSql = string.Format(
            System.Globalization.CultureInfo.InvariantCulture, @"
INSERT INTO dbo.Seats (ArtistId, Block, [Row], Number, IsAvailable, Price)
SELECT a.ArtistId, b.Block, r.n, s.n, 1, a.BasePrice + b.Premium
FROM dbo.Artists a
CROSS JOIN (VALUES ('A', {0}, {1}, {2}), ('B', {3}, {4}, 0)) AS b(Block, RowTotal, SeatTotal, Premium)
JOIN (VALUES (1),(2),(3),(4),(5),(6),(7),(8),(9),(10),(11),(12),(13),(14),(15),(16),(17),(18),(19),(20)) AS r(n)
    ON r.n <= b.RowTotal
JOIN (VALUES (1),(2),(3),(4),(5),(6),(7),(8),(9),(10),(11),(12),(13),(14),(15),(16),(17),(18),(19),(20)) AS s(n)
    ON s.n <= b.SeatTotal
WHERE NOT EXISTS (SELECT 1 FROM dbo.Seats x WHERE x.ArtistId = a.ArtistId);",
            SeatLayout.BlockARows, SeatLayout.BlockASeatsPerRow, SeatLayout.BlockAPremium,
            SeatLayout.BlockBRows, SeatLayout.BlockBSeatsPerRow);

        private static Artist A(string name, string image, int year, int month, int day, string city, string venue)
        {
            return new Artist
            {
                Name = name,
                Image = image,
                EventDate = new DateTime(year, month, day, 21, 0, 0),
                City = city,
                Venue = venue,
                BasePrice = 300m
            };
        }

        private static Artist[] StarterArtists()
        {
            return new[]
            {
                A("Ati242", "Ati242.jpg", 2026, 12, 25, "İstanbul", "Harbiye Açıkhava Tiyatrosu"),
                A("Ayta Sözeri", "Ayta.jpeg", 2027, 1, 12, "Ankara", "Ankara Arena"),
                A("Baneva", "Baneva.jpg", 2027, 1, 15, "İzmir", "Kültürpark Açıkhava"),
                A("Buray", "Buray.jpg", 2027, 1, 18, "Bursa", "Merinos Atatürk Kongre Kültür Merkezi"),
                A("Can Bonomo", "Can Bonomo.jpg", 2027, 1, 20, "Eskişehir", "Vehbi Koç Kongre Merkezi"),
                A("Candan Erçetin", "Candan Erçetin.jpg", 2027, 1, 22, "Antalya", "Konyaaltı Açıkhava Tiyatrosu"),
                A("Dedublüman", "Dedublüman.jpg", 2027, 1, 25, "Mersin", "Mersin Kültür Merkezi"),
                A("Derya Uluğ", "Derya Uluğ.jpg", 2027, 1, 27, "Konya", "Selçuklu Kongre Merkezi"),
                A("Drake", "Drake.jpg", 2027, 1, 30, "İstanbul", "Volkswagen Arena"),
                A("Ebru Gündeş", "Ebru Gündeş.jpg", 2027, 2, 1, "Ankara", "Congresium Ankara"),
                A("Edis", "Edis.jpeg", 2027, 2, 3, "İzmir", "İsmet İnönü Sanat Merkezi"),
                A("Emir Can İğrek", "Emir Can İğrek.jpg", 2027, 2, 5, "Gaziantep", "GAÜN Mavera Kongre Merkezi"),
                A("Emre Aydın", "Emre Aydın.jpg", 2027, 2, 7, "Adana", "Çukurova Üniversitesi Amfi Tiyatro"),
                A("Evgeny Grinko", "Evgeny Grinko.jpg", 2027, 2, 10, "İstanbul", "Zorlu PSM Turkcell Sahnesi"),
                A("Fatma Turgut", "Fatma Turgut.jpg", 2027, 2, 12, "Ankara", "Atatürk Kültür Merkezi"),
                A("Fazıl Say", "Fazıl Say.jpg", 2027, 2, 14, "İzmir", "Ahmed Adnan Saygun Sanat Merkezi"),
                A("Haluk Levent", "haluk.jpg", 2027, 2, 16, "Antalya", "ASAT Açıkhava Sahnesi"),
                A("Hande Yener", "Hande Yener.jpg", 2027, 2, 18, "Muğla", "Muğla Büyükşehir Kültür Merkezi"),
                A("Mabel Matiz", "mabel matiz.jpg", 2027, 2, 20, "İstanbul", "Kuruçeşme Açıkhava"),
                A("Mahsun Kırmızıgül", "Mahsun Kırmızıgül.jpg", 2027, 2, 23, "Adana", "Adana Kültür Yolu Açıkhava"),
                A("Megadeth", "Megadeth.jpg", 2027, 2, 25, "İstanbul", "Parkorman"),
                A("Melike Şahin", "Melike Şahin.jpg", 2027, 2, 27, "Ankara", "ODTÜ Vişnelik"),
                A("Murat Boz", "Murat Boz.jpg", 2027, 3, 1, "İzmir", "Halkapınar Spor Salonu"),
                A("Semicenk", "Semicenk.jpg", 2027, 3, 3, "Bursa", "Atatürk Kongre ve Kültür Merkezi"),
                A("Sena Şener", "Sena Şener.jpg", 2027, 3, 5, "Konya", "Selçuklu Kongre Merkezi"),
                A("Sezen Aksu", "Sezen Aksu.jpg", 2027, 3, 7, "Antalya", "Cam Piramit Kongre Merkezi"),
                A("Sibel Can", "Sibel Can.jpg", 2027, 3, 10, "İstanbul", "Tim Show Center"),
                A("Sıla", "Sıla.jpg", 2027, 3, 12, "İzmir", "Bostanlı Suat Taşer Tiyatrosu"),
                A("Simge", "Simge.jpg", 2027, 3, 14, "Bursa", "BAOB Fuar Alanı"),
                A("Şam", "Şam.jpg", 2027, 3, 16, "Mersin", "Yenişehir Atatürk Kültür Merkezi"),
                A("Şebnem Ferah", "Şebnem Ferah.jpg", 2027, 3, 18, "İstanbul", "Volkswagen Arena"),
                A("Yıldız Tilbe", "Yıldız Tilbe.jpg", 2027, 3, 20, "Ankara", "CSO Ada Ankara")
            };
        }
    }
}
