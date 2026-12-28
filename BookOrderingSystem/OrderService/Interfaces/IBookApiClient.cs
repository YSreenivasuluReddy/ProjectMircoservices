using OrderService.DTOs.ResponseDto;

namespace OrderService.Interfaces
{
    public interface IBookApiClient
    {
        //here i create the method to get the stock of the book.
        Task<BookResponseDto?> GetBookByIdAsync(
             int bookId,
             CancellationToken cancellationToken = default);
        //here i create the method to reserve the stock of the book.
        Task<bool> ReserveStockAsync(
           int bookId,
           int quantity,
           CancellationToken cancellationToken = default);

        // here i create the method to release the stock of the book.
        Task<bool> ReleaseStockAsync(
            int bookId,
            int quantity,
            CancellationToken cancellationToken = default);
    }
}
