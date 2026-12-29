using OrderService.DTOs;
using OrderService.DTOs.RequestDto;
using OrderService.DTOs.ResponseDto;

namespace OrderService.Interfaces
{
    public interface IOrderService
    {
        Task<OrderResponseDto> CreateOrderAsync(int userId,CreateOrderDto dto,CancellationToken cancellationToken);

        Task<OrderResponseDto?> GetOrderByIdAsync(int orderId,int userId, CancellationToken cancellationToken = default);

        Task<List<OrderResponseDto>> GetMyOrdersAsync(int userId, CancellationToken cancellationToken = default);
    }
}