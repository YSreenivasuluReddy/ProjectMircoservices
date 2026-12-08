namespace BookService.DTOs.ResponseDTOs
{
    public class BookResponseDto
    {
        public int BookId { get; set; }

        public string Title { get; set; } = string.Empty;

        public string Author { get; set; } = string.Empty;

        public decimal Price { get; set; }

        public string? ImageUrl { get; set; }
        public int Stock { get; set; }
    }
}
