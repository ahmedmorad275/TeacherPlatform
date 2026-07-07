using TeacherPlatform.Domain.Common;
using TeacherPlatform.Domain.Entities.Academic;
using TeacherPlatform.Domain.Entities.Identity;

namespace TeacherPlatform.Domain.Entities.Notifications
{
    public class Announcement : AuditableEntity
    {
        public int TeacherId { get; set; }
        public Teacher Teacher { get; set; } = default!;

        public string Title { get; set; } = default!;
        public string Body { get; set; } = default!;

        public int? TargetGroupId { get; set; }
        public Group? TargetGroup { get; set; }
    }
}