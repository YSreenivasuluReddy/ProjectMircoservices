using OrderService.Models;

namespace OrderService.Interfaces
{
    public interface IOrderRepository
    {
        Task<Order> CreateOrderAsync(Order order);

        Task<Order?> GetOrderByIdAsync(int orderId);

        Task<List<Order>> GetOrdersByUserIdAsync(int userId);

        Task UpdateOrderAsync(Order order);
    }
}