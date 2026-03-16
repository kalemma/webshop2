namespace webshop2.Models
{
    public class Category
    {
        public int Id { get; set; }
        public required string Name { get; set; }

        // relations
        public ICollection<Book> Books { get; set; } = null!;
    }
}
