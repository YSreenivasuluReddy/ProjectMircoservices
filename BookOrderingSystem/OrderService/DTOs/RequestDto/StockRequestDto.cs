using System.ComponentModel.DataAnnotations;

namespace OrderService.DTOs.RequestDto
{
    public class StockRequestDto
    {
        [Range(1, 10000)]
        public int Quantity { get; set; }
    }
}
