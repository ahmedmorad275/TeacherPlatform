namespace TeacherPlatform.Domain.Entities.Identity
{
    public class RefreshToken
    {
        public int UserId { get; set; }
        public User User { get; set; } = null!;

        public string Token { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public DateTime ExpiresAt { get; set; }
        public bool IsExpired => DateTime.UtcNow >= ExpiresAt;

        public bool IsRevoked { get; set; }
        public bool IsActive => !IsRevoked && !IsExpired;
    }
}
