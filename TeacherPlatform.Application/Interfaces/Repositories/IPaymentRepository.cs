using TeacherPlatform.Domain.Entities.Payments;
using TeacherPlatform.Domain.Enums;

namespace TeacherPlatform.Application.Interfaces.Repositories
{
    public interface IPaymentRepository : IGenericRepository<Payment>
    {
        Task<IReadOnlyList<Payment>> GetByMonthYearAsync(int month, int year);
        Task<IReadOnlyList<Payment>> GetFilteredWithDetailsAsync(
            int? month, int? year, int? groupId, PaymentStatus? status);
        Task<IReadOnlyList<Payment>> GetStudentHistoryAsync(int studentId);
    }
}