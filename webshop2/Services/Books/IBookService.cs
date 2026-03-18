using webshop2.Models;

namespace webshop2.Services.Books
{
    public interface IBookService
    {
        Task<List<Book>> GetAllBooksAsync();
        Task<Book> GetBookByIdAsync(int id);
        Task<List<Book>> GetBooksByCategoryAsync(int categoryId);
        Task AddUpdateBookAsync(Book book);
        Task DeleteBookAsync(int id);
        Task<List<Book>> GetBooksByAuthorAsync(int authorId);
    }
}
