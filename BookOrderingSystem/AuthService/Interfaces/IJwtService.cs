using AuthService.Models;

namespace AuthService.Interfaces
{
    public interface IJwtService
    {
        string GenerateAccessToken(User user);

        DateTime GetAccessTokenExpiry();
    }
}
