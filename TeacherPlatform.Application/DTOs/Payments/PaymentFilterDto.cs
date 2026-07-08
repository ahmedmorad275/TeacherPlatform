using TeacherPlatform.Domain.Enums;

namespace TeacherPlatform.Application.DTOs.Payments
{
    public class PaymentFilterDto
    {
        public int? Month { get; set; }
        public int? Year { get; set; }
        public int? GroupId { get; set; }
        public PaymentStatus? Status { get; set; }
    }
}