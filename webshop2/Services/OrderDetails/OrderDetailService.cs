using Microsoft.EntityFrameworkCore;
using webshop2.Data;
using webshop2.Models;

namespace webshop2.Services.OrderDetails
{
    public class OrderDetailService : IOrderDetailService
    {
        private readonly MyDbContext _context;

        public OrderDetailService(MyDbContext dbContext)
        {
            _context = dbContext;
        }

        /// <summary>
        /// inheritddoc 
        /// </summary>
        /// <param name="orderDetail"></param>
        /// <returns></returns>
        public async Task CreateOrderDetailAsync(OrderDetail orderDetail)
        {
            await _context.OrderDetails.AddAsync(orderDetail);
            await _context.SaveChangesAsync();
        }

        /// <summary>
        /// inheritdoc
        /// </summary>
        /// <param name="orderId"></param>
        /// <returns></returns>
        public async Task<List<OrderDetail>> GetOrderDetailItems(int orderId)
        {
            return await _context.OrderDetails.Where(od => od.OrderId == orderId).ToListAsync();
        }
    }
}
