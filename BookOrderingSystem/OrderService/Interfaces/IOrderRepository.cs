using OrderService.Models;

namespace OrderService.Interfaces
{
    public interface IOrderRepository
    {
        Task<Order> CreateOrderAsync(Order order,CancellationToken cancellationToken = default);

        Task<Order?> GetOrderByIdAsync(int orderId,CancellationToken cancellationToken = default);

        Task<List<Order>> GetOrdersByUserIdAsync(int userId,CancellationToken cancellationToken = default);

        Task UpdateOrderAsync(Order order,CancellationToken cancellationToken = default);
    }
}