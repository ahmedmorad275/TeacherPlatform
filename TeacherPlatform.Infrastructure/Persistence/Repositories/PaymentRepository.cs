using Microsoft.EntityFrameworkCore;
using TeacherPlatform.Application.Interfaces.Repositories;
using TeacherPlatform.Domain.Entities.Payments;
using TeacherPlatform.Domain.Enums;

namespace TeacherPlatform.Infrastructure.Persistence.Repositories
{
    public class PaymentRepository : GenericRepository<Payment>, IPaymentRepository
    {
        public PaymentRepository(ApplicationDbContext context) : base(context) { }

        public async Task<IReadOnlyList<Payment>> GetByMonthYearAsync(int month, int year)
            => await _context.Payments
                .Where(p => p.Month == month && p.Year == year)
                .ToListAsync();

        public async Task<IReadOnlyList<Payment>> GetFilteredWithDetailsAsync(
            int? month, int? year, int? groupId, PaymentStatus? status)
        {
            var query = _context.Payments
                .Include(p => p.Student)
                .Include(p => p.CollectedByUser)
                .AsQueryable();

            if (month.HasValue) query = query.Where(p => p.Month == month.Value);
            if (year.HasValue) query = query.Where(p => p.Year == year.Value);
            if (groupId.HasValue) query = query.Where(p => p.Student.GroupId == groupId.Value);
            if (status.HasValue) query = query.Where(p => p.Status == status.Value);

            return await query.OrderByDescending(p => p.Year).ThenByDescending(p => p.Month).ToListAsync();
        }

        public async Task<IReadOnlyList<Payment>> GetStudentHistoryAsync(int studentId)
            => await _context.Payments
                .Include(p => p.CollectedByUser)
                .Where(p => p.StudentId == studentId)
                .OrderByDescending(p => p.Year)
                .ThenByDescending(p => p.Month)
                .ToListAsync();
    }
}