using OrderService.DTOs;
using OrderService.DTOs.RequestDto;
using OrderService.DTOs.ResponseDto;

namespace OrderService.Interfaces
{
    public interface IOrderService
    {
        Task<OrderResponseDto> CreateOrderAsync(
            int userId,
            CreateOrderDto dto);

        Task<OrderResponseDto?> GetOrderByIdAsync(
            int orderId,
            int userId);

        Task<List<OrderResponseDto>> GetMyOrdersAsync(int userId);
    }
}