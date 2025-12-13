namespace CodePassMvc.Models
{
    public class CartItem
    {
        public int SeatId { get; set; }
        public int Row { get; set; }
        public int Number { get; set; }
        public string Block { get; set; }
        public decimal Price { get; set; }
    }
}
