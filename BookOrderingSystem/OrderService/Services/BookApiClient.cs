using System.Net.Http.Json;
using OrderService.DTOs;
using OrderService.DTOs.RequestDto;
using OrderService.DTOs.ResponseDto;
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

        //here i implement business logic to get the stock of the book by id.
        //here Cancellation is a
        public async Task<BookResponseDto?> GetBookByIdAsync(int bookId,CancellationToken cancellationToken = default)
        {
            //here this sends the get request to the BookService.
            var response = await _httpClient.GetAsync(
                $"api/books/{bookId}",
                cancellationToken);
            if (!response.IsSuccessStatusCode)
            {
                return null;
            }
            //here i get the content in json format and return the book response dto.
            return await response.Content.ReadFromJsonAsync<BookResponseDto>(cancellationToken: cancellationToken);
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
            //here find the book by id and reserve the stock of the book.
            var response = await _httpClient.PostAsJsonAsync(
                $"api/books/{bookId}/reserve-stock",
                request,
                cancellationToken);

            return response.IsSuccessStatusCode;
        }

        public async Task<bool> ReleaseStockAsync(int bookId,int quantity,CancellationToken cancellationToken = default)
        {
            var request = new StockRequestDto
            {
                Quantity = quantity
            };

            //here find the book by id and release the stock of the book.
            var response = await _httpClient.PostAsJsonAsync(
                $"api/books/{bookId}/release-stock",
                request,
                cancellationToken);

            return response.IsSuccessStatusCode;
        }
    }
}