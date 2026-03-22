using webshop2.Models;

namespace webshop2.Services.OrderDetails
{
    public interface IOrderDetailService
    {
        /// <summary>
        /// Creates a new order detail record in the database. The method takes an OrderDetail object as a parameter, adds it to the OrderDetails DbSet, and saves the changes to the database asynchronously. This allows for the association of specific books and their quantities with a particular order, facilitating the management of order details within the application.
        /// </summary>
        /// <param name="orderDetail"></param>
        /// <returns></returns>
        Task CreateOrderDetailAsync(OrderDetail orderDetail);

        /// <summary>
        /// Retrieves OrderDetails from a specific order.
        /// </summary>
        /// <param name="orderId"></param>
        /// <returns></returns>
        Task<List<OrderDetail>> GetOrderDetailItems(int orderId);
    }
}
