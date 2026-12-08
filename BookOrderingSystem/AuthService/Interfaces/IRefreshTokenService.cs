using AuthService.Models;

namespace AuthService.Interfaces
{
    public interface IRefreshTokenService
    {
        Task<string> GenerateRefreshTokenAsync(int userId);

        Task<RefreshToken?> ValidateRefreshTokenAsync(string token);

        Task<string?> RotateRefreshTokenAsync(string oldToken);

        Task RevokeRefreshTokenAsync(string token);
    }
}
