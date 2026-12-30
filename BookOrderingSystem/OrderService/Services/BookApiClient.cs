using OrderService.DTOs;
using OrderService.DTOs.RequestDto;
using OrderService.DTOs.ResponseDto;
using OrderService.Interfaces;
using System.Net.Http.Headers;
using System.Net.Http.Json;

namespace OrderService.Services
{
    public class BookApiClient : IBookApiClient
    {
        private readonly HttpClient _httpClient;
        private readonly IServiceTokenProvider _serviceTokenProvider;

        public BookApiClient(HttpClient httpClient, IServiceTokenProvider serviceTokenProvider)
        {
            _httpClient = httpClient;
            _serviceTokenProvider = serviceTokenProvider;
        }

        //here i implement business logic to get the stock of the book by id.
        //here Cancellation is a
        public async Task<BookResponseDto?> GetBookByIdAsync(int bookId,CancellationToken cancellationToken = default)
        {
            //here this sends the get request to the BookService.
            var response = await _httpClient.GetAsync($"api/books/{bookId}",cancellationToken);

            if (!response.IsSuccessStatusCode)
            {
                return null;
            }
            //here i get the content in json format and return the book response dto.
            return await response.Content.ReadFromJsonAsync<BookResponseDto>(cancellationToken: cancellationToken);
        }
        //10 stock - 2 order
        public async Task<bool> ReserveStockAsync( int bookId, int quantity,CancellationToken cancellationToken = default)
        {
            //here i create the stock request dto to send the quantity of the book to reserve.
            var request = new StockRequestDto
            {
                Quantity = quantity
            };

            //here find the book by id and reserve the stock of the book.
            var response = await _httpClient.PostAsJsonAsync($"api/Books/{bookId}/reserve-stock",request,cancellationToken);

            return response.IsSuccessStatusCode;
        }

        public async Task<bool> ReleaseStockAsync(int bookId,int quantity,CancellationToken cancellationToken = default)
        {
            var request = new StockRequestDto
            {
                Quantity = quantity
            };

            //here find the book by id and release the stock of the book.
            var response = await _httpClient.PostAsJsonAsync($"api/Books/{bookId}/release-stock",request,cancellationToken);

            return response.IsSuccessStatusCode;
        }

        // Common method for authenticated stock operations
        //here in parameters i pass the endpoint and stock request dto and cancellation token.
        // endpoint is used to specify the API endpoint for the stock operation (reserve or release).
        //for example, it could be "api/books/{bookId}/reserve-stock" or "api/books/{bookId}/release-stock".

        // StockRequestDto is a data transfer object that contains the quantity of stock to be reserved or released.
        private async Task<bool> SendStockRequestAsync(string endpoint,StockRequestDto request,CancellationToken cancellationToken)
        {
            // Get service JWT from AuthService
            // here i get the service token from the servicetokenprovider class,
            // which is responsible for obtaining the JWT token from the AuthService.
            var token = await _serviceTokenProvider.GetServiceTokenAsync(
                cancellationToken);

            // here i am creating an HttpRequestMessage to send the request to the BookService.
            // HttpRequestMessage is used to create an HTTP request message that can be sent using the HttpClient.
            using var httpRequest = new HttpRequestMessage(HttpMethod.Post,endpoint);

            // it convert the request object to JSON format and set it as the content of the HTTP request.
            httpRequest.Content = JsonContent.Create(request);

            // Attach JWT in Authorization header
            httpRequest.Headers.Authorization =
                new AuthenticationHeaderValue("Bearer", token);

            // Send request to BookService
            using var response = await _httpClient.SendAsync(
                httpRequest,
                cancellationToken);

            return response.IsSuccessStatusCode;
        }
    }
}