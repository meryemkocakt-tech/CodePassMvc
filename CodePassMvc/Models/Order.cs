using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace CodePassMvc.Models
{
    /// <summary>Tamamlanmış bir bilet satın alımı.</summary>
    public class Order
    {
        public int Id { get; set; }

        /// <summary>Kısa, okunabilir bilet kodu, ör. CP-7K2Q9M.</summary>
        [Required, StringLength(20)]
        public string Code { get; set; }

        [Required, StringLength(100)]
        public string Username { get; set; }

        public int ArtistId { get; set; }
        public virtual Artist Artist { get; set; }

        public DateTime CreatedAt { get; set; }
        public decimal Total { get; set; }

        /// <summary>Sadece son 4 hane. Kart numarasının tamamı hiçbir yerde saklanmaz.</summary>
        [StringLength(4)]
        public string CardLast4 { get; set; }

        public virtual List<OrderItem> Items { get; set; }
    }

    public class OrderItem
    {
        public int Id { get; set; }

        public int OrderId { get; set; }
        public virtual Order Order { get; set; }

        public int SeatId { get; set; }

        [StringLength(5)]
        public string Block { get; set; }
        public int Row { get; set; }
        public int Number { get; set; }
        public decimal Price { get; set; }
    }
}
