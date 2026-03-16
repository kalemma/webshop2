namespace webshop2.Models
{
    public class Author
    {
        public int Id { get; set; }
        public required string FirstName { get; set; }
        public required string LastName { get; set; }
        public string? Biography { get; set; }
        public string ImagePath { get; set; }

        // relations
        public ICollection<Book> Books { get; set; } = null!;
    }
}
