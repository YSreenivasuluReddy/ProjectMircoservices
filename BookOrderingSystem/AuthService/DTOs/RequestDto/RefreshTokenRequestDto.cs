using System.ComponentModel.DataAnnotations;

namespace AuthService.DTOs.RequestDto
{
    public class RefreshTokenRequestDto
    {
        [Required]
        public string RefreshToken { get; set; } = string.Empty;
    }
}
