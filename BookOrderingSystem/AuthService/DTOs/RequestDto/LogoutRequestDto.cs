using System.ComponentModel.DataAnnotations;

namespace AuthService.DTOs.RequestDto
{
    public class LogoutRequestDto
    {
        [Required]
        public string RefreshToken { get; set; } = string.Empty;
    }
}
