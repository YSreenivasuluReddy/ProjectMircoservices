using OrderService.DTOs.RequestDto;
using OrderService.DTOs.ResponseDto;
using OrderService.Interfaces;

namespace OrderService.Services
{
    public class ServiceTokenProvider : IServiceTokenProvider
    {
        //IHttpClientFactory is a factory class provided by .NET Core,
        //that allows you to create instances of HttpClient.
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly IConfiguration _configuration;

        // here i created constructor based dependency injection,
        // to inject IHttpClientFactory and IConfiguration into the ServiceTokenProvider class.
        // when the object is created,then it automatically injects the required dependencies into the constructor.
        public ServiceTokenProvider(IHttpClientFactory httpClientFactory,IConfiguration configuration)
        {
            _httpClientFactory = httpClientFactory;
            _configuration = configuration;
        }

        public async Task<string> GetServiceTokenAsync(CancellationToken cancellationToken = default)
        {
            //CancellationToken is used to propagate notifications that operations should be cancelled.
            //It allows you to cancel the operation if needed,
            //for example, if the request takes too long or if the application is shutting down.


            // here it reads the clientId from appsettings.json
            var clientId = _configuration["ServiceAuthentication:ClientId"];
            // here it reads the clientSecret from appsettings.json
            var clientSecret = _configuration["ServiceAuthentication:ClientSecret"];

            if (string.IsNullOrWhiteSpace(clientId) || string.IsNullOrWhiteSpace(clientSecret))
            {
                throw new InvalidOperationException("Service authentication credentials are missing.");
            }

            // here we are creating an HttpClient instance using the IHttpClientFactory,
            // using configuration name "AuthService" which we registered in the Program.cs file.
            var client = _httpClientFactory.CreateClient("AuthService");

            // prepare request DTO
            //i get the configuration values from the appsettings.json file,
            //by using the IConfiguration interface injected into the ServiceTokenProvider class.
            var request = new ServiceTokenRequestDto
            {
                ClientId = clientId,
                ClientSecret = clientSecret
            };

            Console.WriteLine("1. GetServiceTokenAsync STARTED");

            //var client = _httpClientFactory.CreateClient("AuthService");

            Console.WriteLine("2. AuthService URL: " + client.BaseAddress);

            Console.WriteLine("3. Sending service token request");

            // create and sends the request to AuthService
            var response = await client.PostAsJsonAsync("api/auth/service-token",request,cancellationToken);

            Console.WriteLine("4. AuthService Status: " + response.StatusCode);

            response.EnsureSuccessStatusCode();

            // Read JWT response
            //
            var result = await response.Content
                .ReadFromJsonAsync<ServiceTokenResponseDto>(
                    cancellationToken: cancellationToken);

            if (result == null || string.IsNullOrWhiteSpace(result.AccessToken))
            {
                throw new InvalidOperationException(
                    "AuthService did not return a valid service token.");
            }

            return result.AccessToken;
        }
    }
}
