using AuthService.Models;

namespace AuthService.Interfaces
{
    public interface IJwtService
    {
        // generates jwt for customer or admin login
        string GenerateAccessToken(User user);

        DateTime GetAccessTokenExpiry();

        // Generates JWT for service-to-service communication.
        string GenerateServiceToken(string serviceName);
    }
}
