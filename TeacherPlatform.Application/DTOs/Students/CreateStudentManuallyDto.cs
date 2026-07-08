namespace TeacherPlatform.Application.DTOs.Students
{
    public class CreateStudentManuallyDto
    {
        public string FullName { get; set; } = default!;
        public string PhoneNumber { get; set; } = default!;
        public string ParentPhoneNumber { get; set; } = default!;
        public int StageId { get; set; }
        public int GradeId { get; set; }
        public int BranchId { get; set; }
        public int GroupId { get; set; }
    }
}