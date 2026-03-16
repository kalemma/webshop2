using System.Security.Principal;

namespace webshop2.Models
{
    public class Order
    {
        public int Id { get; set; }
        public string Status { get; set; }
        public DateTime OrderDate { get; set; }
        public decimal TotalAmount { get; set; }
        public DateTime? ShippedDate { get; set; }
        public int AccountId { get; set; }

        public Account Account { get; set; } = null!;

        // relations
        public ICollection<OrderDetail> OrderDetails { get; set; } = null!;
    }
}
