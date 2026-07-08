namespace TeacherPlatform.Application.DTOs.Payments
{
    public class GenerateMonthlyDuesDto
    {
        public int Month { get; set; }
        public int Year { get; set; }
        public decimal Amount { get; set; }
        public int? GroupId { get; set; }
    }
}