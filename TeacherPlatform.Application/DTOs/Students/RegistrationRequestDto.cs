using TeacherPlatform.Domain.Enums;

namespace TeacherPlatform.Application.DTOs.Students
{
    public class RegistrationRequestDto
    {
        public int Id { get; set; }
        public string FullName { get; set; } = default!;
        public string PhoneNumber { get; set; } = default!;
        public string ParentPhoneNumber { get; set; } = default!;
        public string StageName { get; set; } = default!;
        public string GradeName { get; set; } = default!;
        public string BranchName { get; set; } = default!;
        public string GroupName { get; set; } = default!;
        public RequestStatus Status { get; set; }
        public string? RejectionReason { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}