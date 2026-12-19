using System.ComponentModel.DataAnnotations;

namespace CodePassMvc.Models
{
    public class Seat
    {
        public int SeatId { get; set; }
        public int ArtistId { get; set; }

        [StringLength(5)]
        public string Block { get; set; }       // A, B
        public int Row { get; set; }
        public int Number { get; set; }

        /// <summary>false = satıldı. Koltuk sadece ödeme tamamlanınca satılmış sayılır.</summary>
        public bool IsAvailable { get; set; }
        public decimal Price { get; set; }

        /// <summary>
        /// İki kişi aynı koltuğu aynı anda satın almaya çalışırsa ikinci kayıt
        /// DbUpdateConcurrencyException alır ve koltuk iki kere satılmaz.
        /// </summary>
        [Timestamp]
        public byte[] RowVersion { get; set; }

        public virtual Artist Artist { get; set; }
    }
}
