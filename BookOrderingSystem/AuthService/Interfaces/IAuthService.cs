using AuthService.DTOs.RequestDto;
using AuthService.DTOs.ResponseDto;

namespace AuthService.Interfaces
{
    public interface IAuthService
    {
        Task<string> RegisterAsync(RegisterRequestDto dto);

        Task<LoginResponseDto> LoginAsync(LoginRequestDto dto);

        Task<LoginResponseDto> RefreshTokenAsync(
            RefreshTokenRequestDto dto);

        Task LogoutAsync(LogoutRequestDto dto);
    }
}
