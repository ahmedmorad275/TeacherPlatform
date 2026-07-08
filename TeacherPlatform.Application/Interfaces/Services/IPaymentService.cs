using TeacherPlatform.Application.DTOs.Payments;

namespace TeacherPlatform.Application.Interfaces.Services
{
    public interface IPaymentService
    {
        Task GenerateMonthlyDuesAsync(GenerateMonthlyDuesDto dto);
        Task RecordPaymentAsync(RecordPaymentDto dto, int collectedByUserId);
        Task<IReadOnlyList<PaymentDto>> GetFilteredAsync(PaymentFilterDto filter);
        Task<IReadOnlyList<PaymentDto>> GetStudentHistoryAsync(int studentId);
    }
}