namespace TeacherPlatform.Application.DTOs.Students
{
    public class StudentFilterDto
    {
        public string? SearchTerm { get; set; } // Search by Name or Phone
        public int? StageId { get; set; }
        public int? GradeId { get; set; }
        public int? BranchId { get; set; }
        public int? GroupId { get; set; }
        public int PageNumber { get; set; } = 1;
        public int PageSize { get; set; } = 20;
    }
}