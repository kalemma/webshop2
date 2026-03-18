using webshop2.Models;

namespace webshop2.Services.Cart
{
    public interface ICartService
    {
        event Action? OnChange;
        /// <summary>
        /// Retrieves all cart items associated with the current session ID from the database and returns them as a list.
        /// </summary>
        /// <returns></returns>
        Task<List<CartItem>> GetCartItemsAsync();

        /// <summary>
        /// Adds a book to the shopping cart. If the book already exists in the cart for the current session, it increments the quantity;
        /// </summary>
        /// <param name="bookId"></param>
        /// <param name="title"></param>
        /// <param name="price"></param>
        /// <returns></returns>
        Task AddToCartAsync(int bookId, string title, decimal price);

        /// <summary>
        /// Removes a book from the shopping cart based on the provided book ID. 
        /// If the book exists in the cart for the current session, it is removed from the database, and changes are saved.
        /// After the operation, any subscribed event handlers are invoked to notify about the change in the cart state.
        /// </summary>
        /// <param name="bookId"></param>
        /// <returns></returns>
        Task RemoveFromCartAsync(int bookId);

        /// <summary>
        /// Updates the quantity of a specific book in the shopping cart. 
        /// If the book exists in the cart for the current session, its quantity is updated to the provided value. 
        /// If the new quantity is less than or equal to zero, the book is removed from the cart. 
        /// After updating the quantity, changes are saved to the database, and any subscribed event handlers are invoked to notify about the change in the cart state.
        /// </summary>
        /// <param name="bookId"></param>
        /// <param name="quantity"></param>
        /// <returns></returns>
        Task UpdateQuantityAsync(int bookId, int quantity);
    }
}
