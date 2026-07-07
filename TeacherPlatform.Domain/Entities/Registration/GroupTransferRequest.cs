using TeacherPlatform.Domain.Common;
using TeacherPlatform.Domain.Entities.Academic;
using TeacherPlatform.Domain.Entities.Identity;
using TeacherPlatform.Domain.Enums;

namespace TeacherPlatform.Domain.Entities.Registration
{
    public class GroupTransferRequest : AuditableEntity
    {
        public int StudentId { get; set; }
        public Student Student { get; set; } = null!;

        public int FromGroupId { get; set; }
        public Group FromGroup { get; set; } = null!;

        public int ToGroupId { get; set; }
        public Group ToGroup { get; set; } = null!;

        public RequestStatus Status { get; set; }
        public DateTime? ReviewedAt { get; set; }

    }
}
