namespace TeacherPlatform.Application.DTOs.Students
{
    public class CreateRegistrationRequestDto
    {
        public string FullName { get; set; } = string.Empty;
        public string PhoneNumber { get; set; } = string.Empty;
        public string ParentPhoneNumber { get; set; } = string.Empty;
        public int StageId { get; set; }
        public int GradeId { get; set; }
        public int BranchId { get; set; }
        public int GroupId { get; set; }
    }
}
}
