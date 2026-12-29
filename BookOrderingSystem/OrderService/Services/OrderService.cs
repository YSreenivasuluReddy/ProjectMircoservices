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

        public async Task<OrderResponseDto> CreateOrderAsync(int userId,CreateOrderDto dto, CancellationToken cancellationToken)
        {
            if (dto.Items == null || dto.Items.Count == 0)
                throw new ArgumentException("Order must contain at least one book.");

            // avoid duplicate book Ids in the same order.
            //here i used linqs.
            //GroupBy id used group the records based on the id.
            //Any is used to checks whether a condition matches or not.
            //Count it is aggregate function to find the count of grouped records.
            if (dto.Items.GroupBy(x => x.BookId).Any(g => g.Count() > 1))
                throw new ArgumentException("Duplicate books are not allowed.");

            var order = new Order
            {
                UserId = userId,
                OrderStatus = "PendingPayment",
                PaymentStatus = "Pending",
                CreatedDate = DateTime.UtcNow
            };

            //here i created list to restore the quantity based on bookid.
            var reservedItems = new List<(int BookId, int Quantity)>();
            try
            {
                foreach (var item in dto.Items)
                {
                    // Step 1: Get actual book details.
                    var book = await _bookApiClient.GetBookByIdAsync(item.BookId, cancellationToken);

                    if (book == null)
                        throw new KeyNotFoundException(
                            $"Book ID {item.BookId} was not found.");

                    // Step 2: Check currently available stock.
                    if (book.Stock < item.Quantity)
                        throw new InvalidOperationException(
                            $"Insufficient stock for {book.Title}.");

                    // Step 3: Reserve stock in BookService.
                    var reserved = await _bookApiClient.ReserveStockAsync(
                        item.BookId,
                        item.Quantity,
                        cancellationToken);

                    if (!reserved)
                        throw new InvalidOperationException(
                            $"Unable to reserve stock for {book.Title}.");

                    reservedItems.Add((item.BookId, item.Quantity));

                    // Step 4: Calculate subtotal.
                    var subtotal = book.Price * item.Quantity;

                    // Step 5: Add order item.
                    order.OrderItems.Add(new OrderItem
                    {
                        BookId = book.BookId,
                        BookTitle = book.Title,
                        UnitPrice = book.Price,
                        Quantity = item.Quantity,
                        SubTotal = subtotal
                    });
                }

                // Step 6: Calculate total order amount.
                order.TotalAmount = order.OrderItems.Sum(x => x.SubTotal);

                // Step 7: Save order in OrderDB.
                var createdOrder = await _repository.CreateOrderAsync(order);

                return MapToResponse(createdOrder);
            }
            catch
            {
                // Compensate previously successful stock reservations.
                foreach (var item in reservedItems)
                {
                    await _bookApiClient.ReleaseStockAsync(
                        item.BookId,
                        item.Quantity,
                        cancellationToken);
                }

                throw;
            }
        }

        public async Task<OrderResponseDto?> GetOrderByIdAsync(int orderId,int userId, CancellationToken cancellationToken = default)
        {
            var order = await _repository.GetOrderByIdAsync(orderId, cancellationToken);

            if (order == null || order.UserId != userId)
                return null;

            return MapToResponse(order);
        }

        public async Task<List<OrderResponseDto>> GetMyOrdersAsync(
            int userId, CancellationToken cancellationToken = default)
        {
            var orders = await _repository.GetOrdersByUserIdAsync(userId, cancellationToken);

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