using TeacherPlatform.Domain.Common;
using TeacherPlatform.Domain.Entities.Identity;
using TeacherPlatform.Domain.Enums;

namespace TeacherPlatform.Domain.Entities.Scheduling
{
    public class Attendance : BaseEntity
    {
        public int StudentId { get; set; }
        public Student Student { get; set; } = null!;

        public int SessionId { get; set; }
        public Session Session { get; set; } = null!;

        public AttendanceStatus Status { get; set; }

        public int RecordedByUserId { get; set; }
        public User RecordedByUser { get; set; } = default!;

        public DateTime RecordedAt { get; set; } = DateTime.UtcNow;
    }
}
