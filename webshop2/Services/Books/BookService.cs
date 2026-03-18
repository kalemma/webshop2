using webshop2.Data;
using webshop2.Models;
using Microsoft.EntityFrameworkCore;

namespace webshop2.Services.Books
{
    public class BookService :IBookService
    {
        private readonly MyDbContext _context;
        public BookService(MyDbContext context)
        {
            _context = context;
        }

        /// <summary>
        /// Retrieves all books from the database, including their associated authors and categories, and returns them as a list.
        /// </summary>
        /// <returns></returns>
        public async Task<List<Book>> GetAllBooksAsync()
        {
            return await _context.Books.Include(b => b.Authors).Include(b => b.Category).ToListAsync();
        }

        /// <summary>
        /// Retrieves a specific book by its ID from the database. If the book exists, it is returned; otherwise, null is returned.
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public async Task<Book> GetBookByIdAsync(int id)
        {
            if (id != 0)
            {
                return _context.Books.Include(b => b.Authors).Include(b => b.Category).FirstOrDefault(b => b.Id == id);
            }
            return null;
        }

        /// <summary>
        /// Retrieves a list of books that belong to a specific category based on the provided category ID. 
        /// The method queries the database for books that have a matching CategoryId and returns the results as a list.
        /// </summary>
        /// <param name="categoryId"></param>
        /// <returns></returns>
        public async Task<List<Book>> GetBooksByCategoryAsync(int categoryId)
        {
            return await _context.Books.Where(b => b.CategoryId == categoryId).ToListAsync();
        }

        /// <summary>
        /// Add a new book or update an existing one based on the presence of an ID. If the ID is 0, a new book is added; 
        /// otherwise, the existing book is updated with the provided details. 
        /// Changes are saved to the database after the operation is completed.
        /// </summary>
        /// <param name="book"></param>
        /// <returns></returns>
        public async Task AddUpdateBookAsync(Book book)
        {
            if (book == null)
            {
                _context.Books.Add(book);
                await _context.SaveChangesAsync();
            }
            else
            {
                var existingBook = await _context.Books.FindAsync(book.Id);
                if (existingBook != null)
                {
                    existingBook.Title = book.Title;
                    existingBook.Description = book.Description;
                    existingBook.Price = book.Price;
                    existingBook.ImagePath = book.ImagePath;
                    existingBook.Authors = book.Authors;
                    existingBook.Category = book.Category;
                    existingBook.ISBN = book.ISBN;
                    _context.Books.Update(existingBook);
                    await _context.SaveChangesAsync();
                }
            }
        }

        /// <summary>
        /// Deletes a book from the database based on its ID. If the book exists, it is removed from the database and changes are saved. 
        /// If the book does not exist, no action is taken.
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public async Task DeleteBookAsync(int id)
        {
            var book = await _context.Books.FindAsync(id);
            if (book != null)
            {
                _context.Books.Remove(book);
                await _context.SaveChangesAsync();
            }
        }

        /// <summary>
        /// Retrieves a list of books associated with a specific author based on the provided author ID. 
        /// The method queries the database for books that have a matching author in their Authors collection and returns the results as a list.
        /// </summary>
        /// <param name="authorId"></param>
        /// <returns></returns>
        public async Task<List<Book>> GetBooksByAuthorAsync(int authorId)
        {
            return await _context.Books
                .Where(b => b.Authors.Any(a => a.Id == authorId))
                .ToListAsync();
        }
    }
}
