namespace CodePassMvc.Models
{
    /// <summary>
    /// Sepetteki bir koltuk. Sadece oturumda (Session) tutulur, veritabanına yazılmaz.
    /// Koltuk sepete eklenince satılmış sayılmaz; ödeme tamamlanınca satılır.
    /// </summary>
    public class CartItem
    {
        public int SeatId { get; set; }
        public int ArtistId { get; set; }
        public string ArtistName { get; set; }
        public int Row { get; set; }
        public int Number { get; set; }
        public string Block { get; set; }
        public decimal Price { get; set; }
    }
}
