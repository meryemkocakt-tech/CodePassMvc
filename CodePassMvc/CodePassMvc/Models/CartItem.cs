using System.ComponentModel.DataAnnotations;

namespace CodePassMvc.Models
{
    public class CartItem
    {
        [Key]
        public int Id { get; set; }   // EF için zorunlu Primary Key

        public int SeatId { get; set; }
        public int Row { get; set; }
        public int Number { get; set; }
        public string Block { get; set; }
        public decimal Price { get; set; }
    }
}
