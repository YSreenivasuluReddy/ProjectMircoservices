using System.Net.Http.Json;
using OrderService.DTOs;
using OrderService.DTOs.RequestDto;
using OrderService.Interfaces;

namespace OrderService.Services
{
    public class BookApiClient : IBookApiClient
    {
        private readonly HttpClient _httpClient;

        public BookApiClient(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<bool> ReserveStockAsync(
            int bookId,
            int quantity,
            CancellationToken cancellationToken = default)
        {
            var request = new StockRequestDto
            {
                Quantity = quantity
            };

            var response = await _httpClient.PostAsJsonAsync(
                $"api/books/{bookId}/reserve-stock",
                request,
                cancellationToken);

            return response.IsSuccessStatusCode;
        }

        public async Task<bool> ReleaseStockAsync(
            int bookId,
            int quantity,
            CancellationToken cancellationToken = default)
        {
            var request = new StockRequestDto
            {
                Quantity = quantity
            };

            var response = await _httpClient.PostAsJsonAsync(
                $"api/books/{bookId}/release-stock",
                request,
                cancellationToken);

            return response.IsSuccessStatusCode;
        }
    }
}