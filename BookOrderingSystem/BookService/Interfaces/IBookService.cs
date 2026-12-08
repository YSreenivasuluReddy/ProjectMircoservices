using BookService.DTOs.RequestDTOs;
using BookService.DTOs.ResponseDTOs;

namespace BookService.Interfaces
{
    public interface IBookService
    {
        Task<List<BookResponseDto>> GetAllBooksAsync();

        Task<BookResponseDto?> GetBookByIdAsync(int id);

        Task<BookResponseDto> AddBookAsync(BookRequestDto dto);

        Task<bool> UpdateBookAsync(int id, BookRequestDto dto);

        Task<bool> DeleteBookAsync(int id);

        Task<bool> ReserveStockAsync(int bookId, int quantity);

        Task<bool> ReleaseStockAsync(int bookId, int quantity);
    }
}
