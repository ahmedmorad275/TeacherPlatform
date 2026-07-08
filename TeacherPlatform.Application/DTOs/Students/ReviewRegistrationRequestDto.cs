namespace TeacherPlatform.Application.DTOs.Students
{
    public class ReviewRegistrationRequestDto
    {
        public bool IsApproved { get; set; }
        public string? RejectionReason { get; set; }
    }
}