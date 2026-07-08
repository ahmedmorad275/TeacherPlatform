namespace TeacherPlatform.Application.DTOs.Students
{
    public class StudentDto
    {
        public int Id { get; set; }
        public string FullName { get; set; } = default!;
        public string PhoneNumber { get; set; } = default!;
        public string ParentPhoneNumber { get; set; } = default!;
        public string StageName { get; set; } = default!;
        public string GradeName { get; set; } = default!;
        public string BranchName { get; set; } = default!;
        public string? GroupName { get; set; }
        public bool IsActive { get; set; }
    }
}