namespace TeacherPlatform.Application.DTOs.Payments
{
    public class RecordPaymentDto
    {
        public int StudentId { get; set; }
        public int Month { get; set; }
        public int Year { get; set; }
        public decimal Amount { get; set; }
    }
}