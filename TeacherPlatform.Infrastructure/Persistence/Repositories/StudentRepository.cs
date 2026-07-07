// Infrastructure/Persistence/Repositories/StudentRepository.cs
using Microsoft.EntityFrameworkCore;
using TeacherPlatform.Application.Interfaces.Repositories;
using TeacherPlatform.Domain.Entities.Identity;

namespace TeacherPlatform.Infrastructure.Persistence.Repositories
{
    public class StudentRepository : GenericRepository<Student>, IStudentRepository
    {
        public StudentRepository(ApplicationDbContext context) : base(context) { }

        public async Task<Student?> GetByPhoneNumberAsync(string phoneNumber)
            => await _context.Students
                .Include(s => s.User)
                .FirstOrDefaultAsync(s => s.User.PhoneNumber == phoneNumber);

        public async Task<Student?> GetWithFullDetailsAsync(int studentId)
            => await _context.Students
                .Include(s => s.User)
                .Include(s => s.Stage)
                .Include(s => s.Grade)
                .Include(s => s.Branch)
                .Include(s => s.Group)
                .FirstOrDefaultAsync(s => s.Id == studentId);

        public async Task<IReadOnlyList<Student>> GetByGroupIdAsync(int groupId)
            => await _context.Students
                .Where(s => s.GroupId == groupId)
                .Include(s => s.User)
                .ToListAsync();
    }
}