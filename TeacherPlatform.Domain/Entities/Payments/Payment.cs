using TeacherPlatform.Domain.Common;
using TeacherPlatform.Domain.Entities.Identity;
using TeacherPlatform.Domain.Enums;

namespace TeacherPlatform.Domain.Entities.Payments
{
    public class Payment : BaseEntity
    {
        public int StudentId { get; set; }
        public Student Student { get; set; } = null!;

        public decimal Amount { get; set; }

        public int Month { get; set; }
        public int Year { get; set; }

        public int? CollectedByUserId { get; set; }
        public User? CollectedByUser { get; set; }

        public PaymentStatus Status { get; set; }
        public DateTime? PaymentDate { get; set; }
    }
}
