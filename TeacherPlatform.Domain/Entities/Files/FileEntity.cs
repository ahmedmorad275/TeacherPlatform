using TeacherPlatform.Domain.Common;
using TeacherPlatform.Domain.Entities.Academic;
using TeacherPlatform.Domain.Entities.Identity;
using TeacherPlatform.Domain.Enums;

namespace TeacherPlatform.Domain.Entities.Files
{
    public class FileEntity : AuditableEntity
    {
        public int UploadedByUserId { get; set; }
        public User UploadedByUser { get; set; } = default!;

        public string FileUrl { get; set; } = default!;
        public FileType FileType { get; set; }

        public int? TargetGroupId { get; set; }
        public Group? TargetGroup { get; set; }

        public int? TargetStageId { get; set; }
        public Stage? TargetStage { get; set; }
    }
}