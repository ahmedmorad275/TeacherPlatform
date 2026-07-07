using TeacherPlatform.Domain.Common;
using TeacherPlatform.Domain.Entities.Academic;
using TeacherPlatform.Domain.Enums;

namespace TeacherPlatform.Domain.Entities.Registration
{
    public class StudentRegistrationRequest : AuditableEntity
    {
        public string FullName { get; set; } = string.Empty;
        public string PhoneNumber { get; set; } = string.Empty;
        public string ParentPhoneNumber { get; set; } = string.Empty;

        public int StageId { get; set; }
        public Stage Stage { get; set; } = null!;

        public int GradeId { get; set; }
        public Grade Grade { get; set; } = null!;

        public int GroupId { get; set; }
        public Group Group { get; set; } = null!;

        public int BranchId { get; set; }
        public Branch Branch { get; set; } = null!;

        public RequestStatus Status { get; set; }
        public string? RejectionReason { get; set; }

        public DateTime? ReviewedAt { get; set; }
    }
}
