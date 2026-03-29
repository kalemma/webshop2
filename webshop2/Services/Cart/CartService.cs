using webshop2.Data;
using webshop2.Models;
using webshop2.Services.Session;
using Microsoft.AspNetCore.Components.Server.ProtectedBrowserStorage;

namespace webshop2.Services.Cart
{
    public class CartService : ICartService
    {
        private readonly MyDbContext _context;
        private readonly SessionService _session;

        public event Action? OnChange;

        public CartService(MyDbContext context, SessionService session)
        {
            _context = context;
            _session = session;
        }
        
        private string sessionId => _session.GetOrCreateSessionId(); 

        /// <summary>
        /// inheritdoc
        /// </summary>
        /// <returns></returns>
        public async Task<List<CartItem>> GetCartItemsAsync()
        {

            return _context.CartItems.Where(c => c.SessionId == sessionId).ToList();
        }

        /// <summary>
        /// inheritdoc
        /// </summary>
        /// <returns></returns>
        public async Task AddToCartAsync(int bookId, string title, decimal price)
        {
            var existing = _context.CartItems
                           .FirstOrDefault(i => i.SessionId == sessionId && i.BookId == bookId);

            if (existing != null)
                existing.Quantity++;
            else
                _context.CartItems.Add(new CartItem
                {
                    SessionId = sessionId,
                    BookId = bookId,
                    Title = title,
                    Price = price,
                    Quantity = 1
                });

            await _context.SaveChangesAsync();
            OnChange?.Invoke();
        }

        /// <summary>
        /// inheritdoc
        /// </summary>
        /// <returns></returns>
        public async Task RemoveFromCartAsync(int bookId)
        {
            var item = await _context.CartItems.FindAsync(bookId, sessionId);
            if (item != null) _context.CartItems.Remove(item);
            await _context.SaveChangesAsync();
            OnChange?.Invoke();
        }

        /// <summary>
        /// inheritdoc
        /// </summary>
        /// <returns></returns>
        public async Task UpdateQuantityAsync(int bookId, int quantity)
        {
            var item = await _context.CartItems.FindAsync(bookId, sessionId);
            if (item == null)
            {
                return;
            }
            if (quantity < 0)
            {
                item.Quantity -= 1;
                if (item.Quantity <= 0)
                {
                    _context.CartItems.Remove(item);
                }
            }
            else
            {
                item.Quantity += 1;
            }

            await _context.SaveChangesAsync();
            OnChange?.Invoke();
        }
    }
}
