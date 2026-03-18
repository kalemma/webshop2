using webshop2.Models;

namespace webshop2.Services.Orders
{
    public interface IOrderService
    {
        Task CreateOrderAsync(Order order);
    }
}
