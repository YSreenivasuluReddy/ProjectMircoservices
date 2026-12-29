using AuthService.DTOs.RequestDto;
using AuthService.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace AuthService.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _authService;
        private readonly IJwtService _jwtService;
        private readonly IConfiguration _configuration;

        public AuthController(IAuthService authService,IJwtService jwtService,IConfiguration configuration)
        {
            _authService = authService;
            _jwtService = jwtService;
            _configuration = configuration;
        }

        [HttpPost("register")]
        [AllowAnonymous]
        //[AllowAnonymous] - is used to allow unauthenticated users to access specific endpoints.
        //here when user sends register request,
        // this Register method receives the request and calls the service method,
        // to handle the bussiness logic.
        public async Task<IActionResult> Register(RegisterRequestDto dto)
        {
            var result = await _authService.RegisterAsync(dto);

            return Ok(new { message = result });
        }

        [HttpPost("login")]
        [AllowAnonymous]
        // here i created the method to receive the email and password and calls the service.
        public async Task<IActionResult> Login(LoginRequestDto dto)
        {
            var result = await _authService.LoginAsync(dto);

            return Ok(result);
        }

        [HttpPost("refresh")]
        [AllowAnonymous]
        // here i created the method when the acess token expires it is used to generate new access token by using this token.
        public async Task<IActionResult> RefreshToken(
            RefreshTokenRequestDto dto)
        {
            var result = await _authService.RefreshTokenAsync(dto);

            return Ok(result);
        }

        [HttpPost("logout")]
        [AllowAnonymous]
        public async Task<IActionResult> Logout(
            LogoutRequestDto dto)
        {
            await _authService.LogoutAsync(dto);

            return Ok(new { message = "Logged out successfully." });
        }

        [HttpPost("service-token")]
        [AllowAnonymous]
        public IActionResult GetServiceToken(ServiceTokenRequestDto dto)
        {
            var clientId =
                _configuration["ServiceAuthentication:ClientId"];

            var clientSecret =
                _configuration["ServiceAuthentication:ClientSecret"];

            if (string.IsNullOrWhiteSpace(clientId) || string.IsNullOrWhiteSpace(clientSecret))
            {
                return StatusCode(500,
                    "Service authentication is not configured.");
            }

            if (dto.ClientId != clientId ||
                dto.ClientSecret != clientSecret)
            {
                return Unauthorized("Invalid service credentials.");
            }

            var token = _jwtService.GenerateServiceToken("OrderService");

            return Ok(new
            {
                accessToken = token,
                expiresIn = 300
            });
        }
    }
}
