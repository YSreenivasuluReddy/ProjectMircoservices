using BookService.Models;

namespace BookService.Interfaces
{
    public interface IBookRepository
    {
        Task<List<Book>> GetAllBooksAsync();

        Task<Book?> GetBookByIdAsync(int id);

        Task<Book> AddBookAsync(Book book);

        Task UpdateBookAsync(Book book);

        Task<bool> DeleteBookAsync(Book book);

        Task<bool> ReserveStockAsync(int bookId, int quantity);

        Task<bool> ReleaseStockAsync(int bookId, int quantity);
    }
}
