using System.ComponentModel.DataAnnotations;

namespace OrderService.DTOs.RequestDto
{
    public class CreateOrderDto
    {
        [Required]
        [MinLength(1)]
        public List<CreateOrderItemDto> Items { get; set; }
            = new();
    }
    public class CreateOrderItemDto
    {
        [Range(1, int.MaxValue)]
        public int BookId { get; set; }

        [Range(1, 100)]
        public int Quantity { get; set; }
    }
}
