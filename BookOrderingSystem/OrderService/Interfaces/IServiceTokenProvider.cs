namespace OrderService.Interfaces
{
    public interface IServiceTokenProvider
    {
        Task<string> GetServiceTokenAsync(CancellationToken cancellationToken = default);
    }
}
