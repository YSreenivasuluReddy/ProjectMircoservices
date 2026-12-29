namespace OrderService.DTOs.ResponseDto
{
    public class ServiceTokenResponseDto
    {
        public string AccessToken { get; set; } = string.Empty;

        public int ExpiresIn { get; set; }
    }
}
