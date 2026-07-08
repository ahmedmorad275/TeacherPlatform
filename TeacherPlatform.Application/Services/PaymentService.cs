// Application/Services/PaymentService.cs
using TeacherPlatform.Application.DTOs.Payments;
using TeacherPlatform.Application.Interfaces.Persistence;
using TeacherPlatform.Application.Interfaces.Services;
using TeacherPlatform.Domain.Entities.Payments;
using TeacherPlatform.Domain.Enums;
using TeacherPlatform.Domain.Exceptions;

namespace TeacherPlatform.Application.Services
{
    public class PaymentService : IPaymentService
    {
        private readonly IUnitOfWork _uow;

        public PaymentService(IUnitOfWork unitOfWork)
        {
            _uow = unitOfWork;
        }

        public async Task GenerateMonthlyDuesAsync(GenerateMonthlyDuesDto dto)
        {
            var students = dto.GroupId.HasValue
                ? await _uow.Students.GetByGroupIdAsync(dto.GroupId.Value)
                : await _uow.Students.GetAllAsync();

            var existingPayments = await _uow.Payments.GetByMonthYearAsync(dto.Month, dto.Year);
            var studentIdsWithExisting = existingPayments.Select(p => p.StudentId).ToHashSet();

            foreach (var student in students)
            {
                if (studentIdsWithExisting.Contains(student.Id))
                    continue;

                var payment = new Payment
                {
                    StudentId = student.Id,
                    Month = dto.Month,
                    Year = dto.Year,
                    Amount = dto.Amount,
                    Status = PaymentStatus.Unpaid
                };

                await _uow.Payments.AddAsync(payment);
            }

            await _uow.SaveChangesAsync();
        }

        public async Task RecordPaymentAsync(RecordPaymentDto dto, int collectedByUserId)
        {
            var existingPayment = await _uow.Payments
                .FirstOrDefaultAsync(p => p.StudentId == dto.StudentId && p.Month == dto.Month && p.Year == dto.Year);

            if (existingPayment is not null)
            {
                if (existingPayment.Status == PaymentStatus.Paid)
                    throw new BusinessRuleException("تم تسجيل دفع هذا الشهر بالفعل");

                existingPayment.Status = PaymentStatus.Paid;
                existingPayment.Amount = dto.Amount;
                existingPayment.CollectedByUserId = collectedByUserId;
                existingPayment.PaymentDate = DateTime.UtcNow;
            }
            else
            {
                var payment = new Payment
                {
                    StudentId = dto.StudentId,
                    Month = dto.Month,
                    Year = dto.Year,
                    Amount = dto.Amount,
                    Status = PaymentStatus.Paid,
                    CollectedByUserId = collectedByUserId,
                    PaymentDate = DateTime.UtcNow
                };

                await _uow.Payments.AddAsync(payment);
            }

            await _uow.SaveChangesAsync();
        }

        public async Task<IReadOnlyList<PaymentDto>> GetFilteredAsync(PaymentFilterDto filter)
        {
            var payments = await _uow.Payments.GetFilteredWithDetailsAsync(
                filter.Month, filter.Year, filter.GroupId, filter.Status);

            return payments.Select(MapToDto).ToList();
        }

        public async Task<IReadOnlyList<PaymentDto>> GetStudentHistoryAsync(int studentId)
        {
            var payments = await _uow.Payments.GetStudentHistoryAsync(studentId);
            return payments.Select(MapToDto).ToList();
        }

        private static PaymentDto MapToDto(Payment p) => new()
        {
            Id = p.Id,
            StudentId = p.StudentId,
            StudentName = p.Student.FullName,
            Month = p.Month,
            Year = p.Year,
            Amount = p.Amount,
            Status = p.Status,
            CollectedByName = p.CollectedByUser?.PhoneNumber,
            PaymentDate = p.PaymentDate
        };
    }
}