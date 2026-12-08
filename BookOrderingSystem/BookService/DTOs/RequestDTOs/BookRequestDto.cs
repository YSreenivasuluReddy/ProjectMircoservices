using System.ComponentModel.DataAnnotations;

namespace BookService.DTOs.RequestDTOs
{
    public class BookRequestDto
    {
        [Required]
        [StringLength(150)]
        public string Title { get; set; } = string.Empty;

        [Required]
        [StringLength(100)]
        public string Author { get; set; } = string.Empty;

        [Range(1, 100000)]
        public decimal Price { get; set; }

        [Range(0, 100000)]
        public int Stock { get; set; }

        public IFormFile? Image { get; set; }
    }
}
