using webshop2.Models;

namespace webshop2.Services.Books
{
    public interface IBookService
    {
        /// <summary>
        /// Retrieves all books from the database, including their associated authors and categories, and returns them as a list.
        /// </summary>
        /// <returns></returns>
        Task<List<Book>> GetAllBooksAsync();
        Task<Book> GetBookByIdAsync(int id);
        Task<List<Book>> GetBooksByCategoryAsync(int categoryId);
        Task AddUpdateBookAsync(Book book);
        Task DeleteBookAsync(int id);
        Task<List<Book>> GetBooksByAuthorAsync(int authorId);
    }
}
