namespace TeacherPlatform.Application.DTOs.Scheduling
{
    public class CreateManualSessionDto
    {
        public int GroupId { get; set; }
        public DateOnly Date { get; set; }
        public TimeSpan StartTime { get; set; }
    }
}