namespace webshop2.Models
{
    public class CartItem
    {
        public int BookId { get; set; }
        public string Title { get; set; } = "";

        public decimal Price { get; set; }
        public int Quantity { get; set; }

        public string SessionId { get; set; }

        public decimal Total => Price * Quantity;
    }
}
