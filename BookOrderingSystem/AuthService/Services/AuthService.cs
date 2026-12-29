using AuthService.DTOs;
using AuthService.DTOs.RequestDto;
using AuthService.DTOs.ResponseDto;
using AuthService.Interfaces;
using AuthService.Models;

namespace AuthService.Services
{
    public class AuthService : IAuthService
    {
        private readonly IAuthRepository _authRepository;
        private readonly IRefreshTokenService _refreshTokenService;
        private readonly IJwtService _jwtService;

        public AuthService(
            IAuthRepository authRepository,
            IRefreshTokenService refreshTokenService,
            IJwtService jwtService)
        {
            _authRepository = authRepository;
            _refreshTokenService = refreshTokenService;
            _jwtService = jwtService;
        }

        // 1. User Registration
        public async Task<string> RegisterAsync(
            RegisterRequestDto dto)
        {
            var email = dto.Email.Trim().ToLowerInvariant();

            // Check whether email already exists
            var existingUser =
                await _authRepository.GetUserByEmailAsync(email);

            if (existingUser != null)
            {
                throw new InvalidOperationException(
                    "Email is already registered.");
            }

            // Create new user
            var user = new User
            {
                FullName = dto.FullName.Trim(),
                Email = email,

                // Hash password using BCrypt
                PasswordHash = BCrypt.Net.BCrypt.HashPassword(
                    dto.Password),

                // Public registration always creates Customer
                Role = "Customer",

                IsActive = true,
                CreatedDate = DateTime.UtcNow
            };

            await _authRepository.AddUserAsync(user);

            return "User registered successfully.";
        }

        // 2. User Login
        public async Task<LoginResponseDto> LoginAsync(
            LoginRequestDto dto)
        {
            var email = dto.Email.Trim().ToLowerInvariant();

            // Find user by email
            var user =
                await _authRepository.GetUserByEmailAsync(email);

            // Validate email and password
            if (user == null ||
                !BCrypt.Net.BCrypt.Verify(
                    dto.Password,
                    user.PasswordHash))
            {
                throw new UnauthorizedAccessException(
                    "Invalid email or password.");
            }

            // Check account status
            if (!user.IsActive)
            {
                throw new UnauthorizedAccessException(
                    "Your account is inactive.");
            }

            // Generate refresh token through RefreshTokenService
            var refreshToken =
                await _refreshTokenService.GenerateRefreshTokenAsync(
                    user.UserId);

            // Generate access token and prepare response
            return CreateLoginResponse(user, refreshToken);
        }

        // 3. Refresh Access Token
        public async Task<LoginResponseDto> RefreshTokenAsync(
            RefreshTokenRequestDto dto)
        {
            // Validate existing refresh token
            var existingToken =
                await _refreshTokenService.ValidateRefreshTokenAsync(
                    dto.RefreshToken);

            if (existingToken == null ||
                existingToken.User == null)
            {
                throw new UnauthorizedAccessException(
                    "Invalid or expired refresh token.");
            }

            // Rotate old refresh token
            var newRefreshToken =
                await _refreshTokenService.RotateRefreshTokenAsync(
                    dto.RefreshToken);

            if (newRefreshToken == null)
            {
                throw new UnauthorizedAccessException(
                    "Refresh token is invalid or already used.");
            }

            // Generate new access token
            return CreateLoginResponse(
                existingToken.User,
                newRefreshToken);
        }

        // 4. User Logout
        public async Task LogoutAsync(
            LogoutRequestDto dto)
        {
            // Revoke refresh token
            await _refreshTokenService.RevokeRefreshTokenAsync(
                dto.RefreshToken);
        }

        // Common response creation method
        private LoginResponseDto CreateLoginResponse(User user,string refreshToken)
        {
            return new LoginResponseDto
            {
                AccessToken =
                    _jwtService.GenerateAccessToken(user),

                RefreshToken = refreshToken,

                AccessTokenExpiresAt =
                    _jwtService.GetAccessTokenExpiry(),

                UserId = user.UserId,

                FullName = user.FullName,

                Email = user.Email,

                Role = user.Role
                
            };
        }
    }
}