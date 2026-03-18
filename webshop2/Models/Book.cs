using System.ComponentModel.DataAnnotations;

namespace webshop2.Models
{
    public class Book
    {
        public int Id { get; set; }
        public required string Title { get; set; }
        public int Pages { get; set; }
        public string Description { get; set; }
        public string? ImagePath { get; set; }
        public DateTime PublicationDate { get; set; }
        public decimal Price { get; set; }
        [RegularExpression(@"^(?=(?:\D*\d){10}(?:(?:\D*\d){3})?$)[\d-]+$")]
        public string ISBN { get; set; }
        public int CategoryId { get; set; }
        public string Language {  get; set; }

        // relations
        public Category Category { get; set; } = null!;
        public ICollection<Author> Authors { get; set; } = null!;
        public ICollection<OrderDetail>? OrderDetails { get; set; }
    }
}
