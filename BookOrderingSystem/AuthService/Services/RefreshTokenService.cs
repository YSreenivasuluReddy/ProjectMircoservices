using AuthService.Interfaces;
using AuthService.Models;
using Microsoft.AspNetCore.WebUtilities;
using System.Security.Cryptography;
using System.Text;

namespace AuthService.Services
{
    public class RefreshTokenService : IRefreshTokenService
    {
        private readonly IRefreshTokenRepository _repository;

        public RefreshTokenService(
            IRefreshTokenRepository repository)
        {
            _repository = repository;
        }

        // Generate a new refresh token
        public async Task<string> GenerateRefreshTokenAsync(int userId)
        {
            //here i created one variable to store the token comes from the GenerateSecureToken();
            var rawToken = GenerateSecureToken();

            var refreshToken = new RefreshToken
            {
                UserId = userId,
                //here it gets the algorithm random token.
                TokenHash = HashToken(rawToken),
                CreatedAt = DateTime.UtcNow,
                ExpiresAt = DateTime.UtcNow.AddDays(7)
            };

            await _repository.AddAsync(refreshToken);

            // Return raw token to the client, never store it in DB.
            return rawToken;
        }

        // Validate the refresh token
        public async Task<RefreshToken?> ValidateRefreshTokenAsync(
            string token)
        {
            var tokenHash = HashToken(token);

            var storedToken =
                await _repository.GetByHashAsync(tokenHash);

            if (storedToken == null ||
                storedToken.RevokedAt != null ||
                storedToken.ExpiresAt <= DateTime.UtcNow ||
                storedToken.User == null ||
                !storedToken.User.IsActive)
            {
                return null;
            }

            return storedToken;
        }

        // Rotate old refresh token and issue a new one
        public async Task<string?> RotateRefreshTokenAsync(
            string oldToken)
        {
            var existingToken =
                await ValidateRefreshTokenAsync(oldToken);

            if (existingToken == null)
                return null;

            var newRawToken = GenerateSecureToken();

            var newRefreshToken = new RefreshToken
            {
                UserId = existingToken.UserId,
                TokenHash = HashToken(newRawToken),
                CreatedAt = DateTime.UtcNow,
                ExpiresAt = DateTime.UtcNow.AddDays(7)
            };

            var rotated = await _repository.RotateAsync(
                existingToken,
                newRefreshToken);

            if (!rotated)
                return null;

            return newRawToken;
        }

        // Revoke refresh token during logout
        public async Task RevokeRefreshTokenAsync(string token)
        {
            var existingToken =
                await ValidateRefreshTokenAsync(token);

            if (existingToken == null)
                return;

            await _repository.RevokeAsync(existingToken);
        }

        private static string GenerateSecureToken()
        {
            var randomBytes = RandomNumberGenerator.GetBytes(64);

            return WebEncoders.Base64UrlEncode(randomBytes);
        }

        private static string HashToken(string token)
        {
            var hash = SHA256.HashData(
                Encoding.UTF8.GetBytes(token));

            return Convert.ToHexString(hash);
        }
    }
}