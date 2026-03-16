namespace webshop2.Models
{
    public class OrderDetail
    {
        public int OrderId { get; set; }
        public Order Order { get; set; } = null!;

        public int BookId { get; set; }
        public Book Book { get; set; } = null!;

        public required int Quantity { get; set; }
        public int? OrderLineNumber { get; set; }
    }
}
