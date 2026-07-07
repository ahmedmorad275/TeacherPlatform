using TeacherPlatform.Domain.Common;

namespace TeacherPlatform.Domain.Entities.Identity
{
    public class Teacher : AuditableEntity
    {
        public string FullName { get; set; } = string.Empty;
        public int UserId { get; set; }
        public User User { get; set; } = null!;
    }
}
