namespace OrderService.Interfaces
{
    public interface IBookApiClient
    {
        Task<bool> ReserveStockAsync(
           int bookId,
           int quantity,
           CancellationToken cancellationToken = default);

        Task<bool> ReleaseStockAsync(
            int bookId,
            int quantity,
            CancellationToken cancellationToken = default);
    }
}
