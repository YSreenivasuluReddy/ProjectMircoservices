using AuthService.Models;

namespace AuthService.Interfaces
{
    public interface IRefreshTokenRepository
    {
        Task<RefreshToken?> GetByHashAsync(string tokenHash);

        Task AddAsync(RefreshToken token);

        Task<bool> RotateAsync(
            RefreshToken existingToken,
            RefreshToken newToken);

        Task RevokeAsync(RefreshToken token);
    }
}
