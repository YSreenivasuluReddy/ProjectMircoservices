using OrderService.DTOs;
using OrderService.DTOs.RequestDto;
using OrderService.DTOs.ResponseDto;
using OrderService.Interfaces;
using OrderService.Models;

namespace OrderService.Services
{
    public class OrderService : IOrderService
    {
        private readonly IOrderRepository _repository;
        private readonly IBookApiClient _bookApiClient;

        public OrderService(
            IOrderRepository repository,
            IBookApiClient bookApiClient)
        {
            _repository = repository;
            _bookApiClient = bookApiClient;
        }

        public async Task<OrderResponseDto> CreateOrderAsync(int userId,CreateOrderDto dto)
        {
            var order = new Order
            {
                UserId = userId,
                OrderStatus = "PendingPayment",
                PaymentStatus = "Pending",
                CreatedDate = DateTime.UtcNow
            };

            // Process each requested book.
            foreach (var item in dto.Items)
            {
                // We will fetch book details from BookService here.
                // Never trust prices sent by Angular.

                // Stock reservation will be performed through BookService.
                bool reserved = await _bookApiClient.ReserveStockAsync(
                    item.BookId,
                    item.Quantity);

                if (!reserved)
                {
                    // Release stock already reserved for earlier items.
                    foreach (var previousItem in order.OrderItems)
                    {
                        await _bookApiClient.ReleaseStockAsync(
                            previousItem.BookId,
                            previousItem.Quantity);
                    }

                    throw new InvalidOperationException(
                        $"Unable to reserve stock for Book ID {item.BookId}.");
                }

                // Temporary placeholder until BookService book-details
                // API integration is added.
                var orderItem = new OrderItem
                {
                    BookId = item.BookId,
                    BookTitle = "Book details pending integration",
                    UnitPrice = 0,
                    Quantity = item.Quantity,
                    SubTotal = 0
                };

                order.OrderItems.Add(orderItem);
            }

            order.TotalAmount = order.OrderItems.Sum(
                x => x.SubTotal);

            var createdOrder = await _repository.CreateOrderAsync(order);

            return MapToResponse(createdOrder);
        }

        public async Task<OrderResponseDto?> GetOrderByIdAsync(
            int orderId,
            int userId)
        {
            var order = await _repository.GetOrderByIdAsync(orderId);

            if (order == null || order.UserId != userId)
                return null;

            return MapToResponse(order);
        }

        public async Task<List<OrderResponseDto>> GetMyOrdersAsync(
            int userId)
        {
            var orders = await _repository.GetOrdersByUserIdAsync(userId);

            return orders.Select(MapToResponse).ToList();
        }

        private static OrderResponseDto MapToResponse(Order order)
        {
            return new OrderResponseDto
            {
                OrderId = order.OrderId,
                UserId = order.UserId,
                TotalAmount = order.TotalAmount,
                OrderStatus = order.OrderStatus,
                PaymentStatus = order.PaymentStatus,
                CreatedDate = order.CreatedDate,

                Items = order.OrderItems.Select(x =>
                    new OrderItemResponseDto
                    {
                        BookId = x.BookId,
                        BookTitle = x.BookTitle,
                        UnitPrice = x.UnitPrice,
                        Quantity = x.Quantity,
                        SubTotal = x.SubTotal
                    }).ToList()
            };
        }
    }
}