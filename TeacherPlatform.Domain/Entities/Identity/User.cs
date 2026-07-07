using TeacherPlatform.Domain.Common;
using TeacherPlatform.Domain.Enums;

namespace TeacherPlatform.Domain.Entities.Identity
{
    public class User : AuditableEntity
    {
        public string PhoneNumber { get; set; } = string.Empty;
        public string PinHash { get; set; } = string.Empty;

        public UserRole Role { get; set; }
        public bool IsActive { get; set; }

        public Teacher? Teacher { get; set; } = null!;
        public Student? Student { get; set; } = null!;
        public Assistant? Assistant { get; set; } = null!;

        public ICollection<RefreshToken> RefreshTokens { get; set; } = [];
    }
}
