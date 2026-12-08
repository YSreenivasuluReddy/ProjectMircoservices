using System.ComponentModel.DataAnnotations;

namespace BookService.DTOs.RequestDTOs
{
    public class StockRequestDto
    {
        [Range(1, 10000)]
        public int Quantity { get; set; }
    }
}
