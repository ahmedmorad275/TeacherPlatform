using TeacherPlatform.Domain.Common;
using TeacherPlatform.Domain.Entities.Academic;

namespace TeacherPlatform.Domain.Entities.Identity
{
    public class Student : AuditableEntity
    {
        public int UserId { get; set; }
        public User User { get; set; } = null!;

        public string FullName { get; set; } = string.Empty;
        public string ParentPhoneNumber { get; set; } = string.Empty;

        public int StageId { get; set; }
        public Stage Stage { get; set; } = null!;

        public int GradeId { get; set; }
        public Grade Grade { get; set; } = null!;

        public int? GroupId { get; set; }
        public Group? Group { get; set; } = null!;

        public int BranchId { get; set; }
        public Branch Branch { get; set; } = null!;

    }
}
