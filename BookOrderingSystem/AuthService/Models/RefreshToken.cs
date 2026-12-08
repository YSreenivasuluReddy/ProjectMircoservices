namespace AuthService.Models
{
    public class RefreshToken
    {
        public int RefreshTokenId { get; set; }

        public int UserId { get; set; }

        // Store the SHA-256 hash, never the raw refresh token.
        public string TokenHash { get; set; } = string.Empty;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public DateTime ExpiresAt { get; set; }

        public DateTime? RevokedAt { get; set; }

        public string? ReplacedByTokenHash { get; set; }

        // Used by EF Core to detect concurrent refresh attempts.
        public byte[] RowVersion { get; set; } = Array.Empty<byte>();

        public User? User { get; set; }
    }
}
