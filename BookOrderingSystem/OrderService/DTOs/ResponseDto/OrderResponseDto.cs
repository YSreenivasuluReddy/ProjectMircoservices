namespace OrderService.DTOs.ResponseDto
{
    public class OrderResponseDto
    {
        public int OrderId { get; set; }

        public int UserId { get; set; }

        public decimal TotalAmount { get; set; }

        public string OrderStatus { get; set; } = string.Empty;

        public string PaymentStatus { get; set; } = string.Empty;

        public DateTime CreatedDate { get; set; }

        public List<OrderItemResponseDto> Items { get; set; }
            = new();
    }
    public class OrderItemResponseDto
    {
        public int BookId { get; set; }

        public string BookTitle { get; set; } = string.Empty;

        public decimal UnitPrice { get; set; }

        public int Quantity { get; set; }

        public decimal SubTotal { get; set; }
    }
}
