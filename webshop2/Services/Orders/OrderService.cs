using webshop2.Data;
using webshop2.Models;
using webshop2.Services.Session;

namespace webshop2.Services.Orders
{
    public class OrderService : IOrderService
    {
        private readonly MyDbContext _context;
        private readonly SessionService _session;

        public OrderService(MyDbContext context, SessionService session)
        {
            _context = context;
            _session = session;
        }
        public async Task CreateOrderAsync(Order order)
        {
            _context.Orders.Add(order);
            await _context.SaveChangesAsync();
        }
    }
}
