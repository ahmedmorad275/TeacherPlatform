using TeacherPlatform.Domain.Enums;

namespace TeacherPlatform.Application.DTOs.Payments
{
    public class PaymentDto
    {
        public int Id { get; set; }
        public int StudentId { get; set; }
        public string StudentName { get; set; } = default!;
        public int Month { get; set; }
        public int Year { get; set; }
        public decimal Amount { get; set; }
        public PaymentStatus Status { get; set; }
        public string? CollectedByName { get; set; }
        public DateTime? PaymentDate { get; set; }
    }
}